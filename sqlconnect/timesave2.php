<?php

$con = mysqli_connect('localhost', 'root', 'root', 'UnityLeaderboard2');

//Check that the connection happened

if(mysqli_connect_error())
{
    echo  "1: Connection Failed"; //Error - connection failed
    exit();
}
//var_dump($_POST);
$mapn = $_POST["mapn"];
$map = "Map" . $mapn . "LapTimes";

$scorecheckquery = "SELECT username, score FROM $map;";
$scorecheck = mysqli_query($con, $scorecheckquery) or die("2 Name Check query failed"); //Error - score check query failed

$response = array();

while($row = mysqli_fetch_assoc($scorecheck))
{
    $response[] = $row;
}

echo json_encode($response);

?>