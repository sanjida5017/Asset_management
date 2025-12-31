"use strict";

var connection = new signalR.HubConnectionBuilder().withUrl("/notificationHub").build();

connection.on("ReceiveMessage", function (user, message) {
    console.log(user + " says " + message);
});

connection.start().catch(function (err) {
    return console.error(err.toString());
});
