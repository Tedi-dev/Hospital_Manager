const roleSelect = document.getElementById("roleSelect");
const document = document.getElementById("doctorFields");

function toggleFields() {
    doctorFields.style.display = roleSelect.Value === "Doctor" ? "block" : "none"
}
roleSelect.addEventListener("change", toggleFields);
toggleFields();