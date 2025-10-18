<?php

$con = mysqli_connect('localhost', 'root', 'root', 'UnityLeaderboard');

//Check that the connection happened

if(mysqli_connect_error())
{
    echo  "1: Connection Failed"; //Error - connection failed3
    exit();
    
}
//print_r($_POST);

$username = $_POST["username"];
$score = $_POST["score"];

//$updatescorequery = "UPDATE players SET score = '$score' WHERE username = '$username';";
$updatescorequery = "UPDATE players SET score = '" . $score . "' WHERE username = '" . $username . "';";


mysqli_query($con, $updatescorequery) or die("4 Insert player query failed"); //Error - insert query failed

echo ("0"); 

?>