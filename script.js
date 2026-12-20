// JavaScript Validation and Interactions

function validateTaskForm() {
    var titleInput = document.getElementById("txtTitle");
    if (titleInput && titleInput.value.trim() === "") {
        alert("Please enter a Task Title!");
        titleInput.focus();
        return false;
    }
    return true;
}

function confirmDelete(taskTitle) {
    return confirm("Are you sure you want to delete the task: '" + taskTitle + "'?");
}
