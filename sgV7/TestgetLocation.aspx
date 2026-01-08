<%@ Page Language="C#" AutoEventWireup="true" CodeFile="TestgetLocation.aspx.cs" Inherits="TestgetLocation" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<%--<head>
  <style>
    #mapholder {
      height: 300px;
      width: 300px;
    }
  </style>
</head>
<body>
<p id="demo">Click the button to get your position.</p>
<button onclick="getLocation()">Try It</button>
<div id="mapholder"></div>
<script src="http://maps.google.com/maps/api/js?sensor=true"></script>
  
<script>
var geocoder;  // this object will handle the position<->address conversion
var x = document.getElementById("demo");

function getLocation() {
    if (navigator.geolocation) {
        navigator.geolocation.getCurrentPosition(showPosition, showError); // , {maximumAge:60000, timeout:5000, enableHighAccuracy:true}
    } else { 
        x.innerHTML = "Geolocation is not supported by this browser.";
    }
}

function showPosition(position) {
     
    lat = position.coords.latitude;
    lon = position.coords.longitude;
    latlon = new google.maps.LatLng(lat, lon);
    // okay, now we have the position (as a google maps latLng object), 
    // now we send this position to geocoder
    // @see  https://developers.google.com/maps/documentation/javascript/geocoding
    geocoder = new google.maps.Geocoder();
    geocoder.geocode({'latLng': latlon}, function(results, status) {
         x.innerHTML =status+ '  '+google.maps.GeocoderStatus.OK;
      if (status == google.maps.GeocoderStatus.OK) {
        var city = getCity(results[0]);
        x.innerHTML = 'city: ' + city;
      }
    });

    mapholder = document.getElementById('mapholder');
    mapholder.style.height = '250px';
    mapholder.style.width = '500px';

    var myOptions = {
      center:latlon,zoom:14,
      mapTypeId:google.maps.MapTypeId.ROADMAP,
      mapTypeControl:false,
      navigationControlOptions:{style:google.maps.NavigationControlStyle.SMALL}
    }
    var map = new google.maps.Map(document.getElementById("mapholder"), myOptions);
    var marker = new google.maps.Marker({
      position:latlon,
      map:map,
      title:"You are here!"
    });
}

function showError(error) {
    switch(error.code) {
        case error.PERMISSION_DENIED:
            x.innerHTML = "User denied the request for Geolocation."
            break;
        case error.POSITION_UNAVAILABLE:

            x.innerHTML = "Location information is unavailable."
            break;
        case error.TIMEOUT:
            x.innerHTML = "The request to get user location timed out."
            break;
        case error.UNKNOWN_ERROR:
            x.innerHTML = "An unknown error occurred."
            break;
    }
}
// more info, see my post on http://stackoverflow.com/questions/27203977/google-api-address-components
function getCity(geocodeResponse) {
  var type = "locality";  //the function will look through the results and find a component with type = 'locatily'.  Then it returns that
  for(var i=0; i < geocodeResponse.address_components.length; i++) {
    for (var j=0; j < geocodeResponse.address_components[i].types.length; j++) {
      if (geocodeResponse.address_components[i].types[j] == type) {
        return geocodeResponse.address_components[i].long_name;
      }
    }
  }
  return '';
}
</script>
</body>--%>
<head>
    <%--<script src="http://maps.google.com/maps/api/js?key=AIzaSyCCKYSmkKTEktE817UPv3IMvLZFDhYARhQ&sensor=true"></script>--%>
    <%--<script src="http://maps.google.com/maps/api/js?sensor=true"></script>--%>
    <%--<script>
    if (navigator.geolocation) {
        navigator.geolocation.getCurrentPosition(

 

    // Success callback

    function(position) {
        var lat = position.coords.latitude;
        var lng = position.coords.longitude;
        alert(lat+' '+lng)
       //var latlng =new google.maps.LatLng(lat, lng);




        //var output = document.getElementById("out");

        //  var img = new Image();
        //       img.src = "https://maps.googleapis.com/maps/api/staticmap?center="+ lat + "," + lng +"&zoom=12&size=400x400&key=AIzaSyCCKYSmkKTEktE817UPv3IMvLZFDhYARhQ"
        //         //  " https://maps.googleapis.com/maps/api/staticmap?center" + lat + "," + lng + "&zoom=13&size=300x300&sensor=false"+"&key=AIzaSyBAP3__MEoGqbE9aHYO6ZQs__qwt6ymMEQ";
        
        //       output.appendChild(img);


       //alert(lat+''+lng)
       // var  latlon = new google.maps.LatLng(lat, lon);
       // alert(latlon);
        //var map = new GMaps({
        //    el: '#map',
        //    lat: lat,
        //    lng: lng
        //});

        // map.addMarker({
        //    lat: lat,
        //    lng: lng
        //});
        /*

        position is an object containing various information about

        the acquired device location:

 

        position = {

            coords: {

                latitude - Geographical latitude in decimal degrees.

                longitude - Geographical longitude in decimal degrees. 

                altitude - Height in meters relative to sea level.

                accuracy - Possible error margin for the coordinates in meters. 

                altitudeAccuracy - Possible error margin for the altitude in meters. 

                heading - The direction of the device in degrees relative to north. 

                speed - The velocity of the device in meters per second.

            }

            timestamp - The time at which the location was retrieved.

        }

        */

 

    },

 

    // Optional error callback

    function(error){
          alert('error')
 

        /* 

        In the error object is stored the reason for the failed attempt:

 

        error = {

            code - Error code representing the type of error 

                    1 - PERMISSION_DENIED

                    2 - POSITION_UNAVAILABLE

                    3 - TIMEOUT

 

            message - Details about the error in human-readable format.

        }

        */

 

    }

);
  
                                } 
else {
 alert('geolocation is not supported')
}
    </script>--%>

    <%--<script type="text/javascript"> 
  var geocoder;

  if (navigator.geolocation) {
    navigator.geolocation.getCurrentPosition(successFunction, errorFunction);
} 
//Get the latitude and the longitude;
function successFunction(position) {
    var lat = position.coords.latitude;
    var lng = position.coords.longitude;
    codeLatLng(lat, lng)
}

function errorFunction(){
    alert("Geocoder failed");
}

  function initialize() {
    geocoder = new google.maps.Geocoder();



  }

  function codeLatLng(lat, lng) {

    var latlng = new google.maps.LatLng(lat, lng);
    geocoder.geocode({'latLng': latlng}, function(results, status) {
      if (status == google.maps.GeocoderStatus.OK) {
      console.log(results)
        if (results[1]) {
         //formatted address
         alert(results[0].formatted_address)
        //find country name
             for (var i=0; i<results[0].address_components.length; i++) {
            for (var b=0;b<results[0].address_components[i].types.length;b++) {

            //there are different types that might hold a city admin_area_lvl_1 usually does in come cases looking for sublocality type will be more appropriate
                if (results[0].address_components[i].types[b] == "administrative_area_level_1") {
                    //this is the object you are looking for
                    city= results[0].address_components[i];
                    break;
                }
            }
        }
        //city data
        alert(city.short_name + " " + city.long_name)


        } else {
          alert("No results found");
        }
      } else {
        alert("Geocoder failed due to: " + status);
      }
    });
  }
</script>--%> 

    <script src="https://ajax.googleapis.com/ajax/libs/jquery/1.11.3/jquery.min.js"></script>
<script>
  //  $(document).ready(function(){
 //       function displayLocation(latitude,longitude){
 //       var request = new XMLHttpRequest();

 //      var method = 'GET';
 //      var url = 'https://maps.googleapis.com/maps/api/geocode/json?latlng=32.632734,51.6941086'+'&sensor=true'+'&key=AIzaSyCdmG2oG5NpQq-pKR7B8NFLLTMAle1Y3W4';
 //      var async = true;

 //      request.open(method, url, async);
 //      request.onreadystatechange = function(){
 //      if(request.readyState == 4 && request.status == 200){
 //        var data = JSON.parse(request.responseText);
 //        alert(request.responseText); // check under which type your city is stored, later comment this line
 //        var addressComponents = data.results[0].address_components;
 //        for(i=0;i<addressComponents.length;i++){
 //           var types = addressComponents[i].types
 //           //alert(types);
 //           if(types=="locality,political"){
 //              alert(addressComponents[i].long_name); // this should be your city, depending on where you are
 //            }
 //          }
 //       //alert(address.city.short_name);
 //      }
 //   };
 //  request.send();
 //};

 //var successCallback = function(position){
 //var x = position.coords.latitude;
 //   var y = position.coords.longitude;
 //   //$('#lat').val(x);
 //   //$('#lng').val(y);
 //   alert(x + ' ' + y);
 
 // };


 //navigator.geolocation.getCurrentPosition(successCallback);

  //});
 </script>


    <script>
        var x = document.getElementById("demo");

        function getLocation() {
            if (navigator.geolocation) {
                navigator.geolocation.getCurrentPosition(showPosition);
            } else {
                x.innerHTML = "Geolocation is not supported by this browser.";
            }
        }

        function showPosition(position) {
          alert("Latitude: " + position.coords.latitude +"Longitude: " + position.coords.longitude);
        }
</script>



</head>
<body  >
    <%--<asp:HiddenField ID="lat" ClientIDMode="Static" runat="server" />
    <asp:HiddenField ID="lng" ClientIDMode="Static" runat="server" />--%>
     <div id="out"></div>
    <button onclick="getLocation()">Try It</button>

<p id="demo"></p>
</body>

</html>
