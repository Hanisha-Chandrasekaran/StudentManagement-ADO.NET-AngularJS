
app.service("StudentService", function ($http, $window) {

    var apiUrl = "https://localhost:7214/api/students";

    // Get JWT authorization headers
    function getHeaders() {
        return {
            headers: {
                Authorization: "Bearer " +
                    $window.sessionStorage.getItem("token")
            }
        };
    }

    // Get all students
    this.getAll = function () {
        return $http.get(apiUrl, getHeaders());
    };

    // Add a student
    this.add = function (student) {
        return $http.post(apiUrl, student, getHeaders());
    };

    // Update a student
    this.update = function (id, student) {
        return $http.put(
            apiUrl + "/" + id,
            student,
            getHeaders()
        );
    };

    // Delete a student
    this.delete = function (id) {
        return $http.delete(
            apiUrl + "/" + id,
            getHeaders()
        );
    };

});
