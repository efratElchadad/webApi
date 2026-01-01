var baseURL = "http://localhost:5168";
function load() {
    fetch(baseURL + '/fly')
        .then((res) => pizza.json())
        .then((data) => fillFlyTbl(data))
        .catch((error) => console.log(error))

}
function fillFlyTbl(data) {
    var table = document.getElementById('flylist');
    data.forEach(function (fly) {
        var tr = document.createElement('tr');
        tr.innerHTML = '<td>' + fly.id + '</td>' +
            '<td>' + fly.number + '</td>' +
            '<td>' + fly.destination + '</td>' +
            '<td>' + fly.date + '</td>';
        var tBody = table.getElementsByTagName('tbody')[0];
        tBody.appendChild(tr);
    });
}
function addFly() {
    var fly={};
    fly.Id=document.getElementById('id').value;
    fly.Number=document.getElementById('number').value;
    fly.destination=document.getElementById('dest').value;
    fly.Date=document.getElementById('date').value;

    var myHeaders = new Headers();
    myHeaders.append("Content-Type", "application/json");

    var raw = JSON.stringify(fly);

    var requestOptions = {
        method: 'POST',
        headers: myHeaders,
        body: raw
    };

    fetch(baseURL+"/Fly", requestOptions)
        .then(response => afterPost())
     
        .catch(error => console.log('error', error));
}

function afterPost(params) {
    alert("");
    load();
}