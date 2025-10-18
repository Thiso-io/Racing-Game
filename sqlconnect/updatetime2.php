<?php

$con = mysqli_connect('localhost', 'root', 'root', 'UnityLeaderboard2');

//Check that the connection happened

if(mysqli_connect_error())
{
    echo  "1: Connection Failed"; //Error - connection failed
    exit();
    
}

$username = $_POST["username"];
$score = $_POST["score"];
$mapn = $_POST["mapn"];

$map = "Map" . $mapn . "LapTimes";

$updatescorequery = "UPDATE $map SET score = '" . $score . "' WHERE username = '" . $username . "';";


mysqli_query($con, $updatescorequery) or die("4 Lap Time Update Failed"); //Error - Lap time not updated successfully

echo ("0"); 

?>