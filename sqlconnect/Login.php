<?php

$con = mysqli_connect('localhost', 'root', 'root', 'UnityLeaderboard');

//Check that the connection happened

if(mysqli_connect_error())
{
    echo  "1: Connection Failed"; // error 1 = connection failed
    exit();
}

//$username = $_POST["username"];
$username = mysqli_real_escape_string($con, $_POST["username"]);
$cleanusername = filter_var($username, FILTER_SANITIZE_STRING, FILTER_FLAG_STRIP_LOW | FILTER_FLAG_STRIP_HIGH);

$password = $_POST["password"];

if($username != $cleanusername)
{
    echo "the username contains characters which are not accepted";
    exit();
}
else
{
    //Check if name exists
    $namecheckquery = "SELECT username, salt, hash, score FROM players WHERE username ='" . $username . "';";
}



var_dump($username);

$namecheck = mysqli_query($con, $namecheckquery) or die("2 Name Check query failed"); //Error - name check query failed
if(mysqli_num_rows($namecheck) != 1)
{
    echo "5: Either no user with name or more than one " ;//Error - number of names matching does not equal one
    exit();
}

//get login information from query
$existinginfo = mysqli_fetch_assoc($namecheck);
$salt = $existinginfo["salt"];
$hash = $existinginfo["hash"];


$loginhash = crypt($password, $salt);
if($hash != $loginhash)
{
    echo "6: incorrect password"; //Error - password does not hash to match table;
}
else
{
    echo "0\t" . $existinginfo["score"] * 10;
}

?>