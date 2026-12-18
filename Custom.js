
document.addEventListener("DOMContentLoaded", function () {

    const checkIn = document.getElementById("checkIn");
    const checkOut = document.getElementById("checkOut");

    if (checkIn && checkOut) {

        checkIn.addEventListener("change", function () {

            checkOut.min = checkIn.value;

            if (checkOut.value && checkOut.value <= checkIn.value) {
                checkOut.value = "";
            }

        });

        checkOut.addEventListener("change", function () {

            if (checkOut.value <= checkIn.value) {
                checkOut.setCustomValidity("Check-out date must be after check-in date.");
            } else {
                checkOut.setCustomValidity("");
            }

        });

    }

});
