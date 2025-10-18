<?php

$con = mysqli_connect('localhost', 'root', 'root', 'UnityLeaderboard2');

//Check that the connection happened

if(mysqli_connect_error())
{
    echo  "1: Connection Failed"; //Error - connection failed
    exit();
}
print_r($_POST);

$username = $_POST["username"];
$password = $_POST["password"];

$defaultvalue = 0;

//Check if name exists

$namecheckquery = "SELECT username FROM Accounts WHERE username ='" . $username . "';";

$namecheck = mysqli_query($con, $namecheckquery) or die("2 Name Check query failed"); //Error - name check query failed

if(mysqli_num_rows($namecheck) > 0)
{
    echo "3 Name already exists"; //Error - name exists cannot register
    exit();
}

//Add the user to the table

$salt = "\$5\$rounds=5000\$" . "hgsukssgdh" . $username . "\$";
$hash = crypt($password , $salt);

$insertuserquery = "INSERT INTO Accounts (username, hash, salt) VALUES ('" . $username . "', '" .$hash . "', '" . $salt . "');";

$insertuserquery2 = "INSERT INTO Map1LapTimes (username, score) VALUES ('" . $username . "', '" . $defaultvalue . "');";
$insertuserquery3 = "INSERT INTO Map2LapTimes (username, score) VALUES ('" . $username . "', '" . $defaultvalue . "');";

mysqli_query($con, $insertuserquery) or die("4 Account creation failed"); //Error - insert query failed
mysqli_query($con, $insertuserquery2) or die("5 Account creation failed"); //Error - insert query failed
mysqli_query($con, $insertuserquery3) or die("6 Account creation failed"); //Error - insert query failed

echo ("0"); 

?>