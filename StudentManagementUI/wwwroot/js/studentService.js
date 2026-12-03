
app.service("StudentService", function ($http) {

    var apiUrl = "https://localhost:7214/api/students";

    this.getAll = function () {
        return $http.get(apiUrl);
    };

    this.add = function (student) {
        return $http.post(apiUrl, student);
    };

    this.update = function (id, student) {
        return $http.put(apiUrl + "/" + id, student);
    };

    this.delete = function (id) {
        return $http.delete(apiUrl + "/" + id);
    };

});
