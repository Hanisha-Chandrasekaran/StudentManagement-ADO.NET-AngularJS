
app.controller("StudentController",
    function ($scope, StudentService, $window) {

        $scope.students = [];
        $scope.message = "";

        $scope.designation =
            $window.sessionStorage.getItem("designation");

        // Empty student form
        $scope.clearForm = function () {
            $scope.student = {
                name: "",
                age: null,
                email: "",
                course: ""
            };
        };

        // Load all student records
        $scope.loadStudents = function () {

            StudentService.getAll()
                .then(function (response) {
                    $scope.students = response.data;
                    $scope.message = "";
                })
                .catch(function (error) {
                    if (error.status === 401) {
                        $scope.message =
                            "Session expired. Please log in again.";
                    } else {
                        $scope.message =
                            "Unable to load student records.";
                    }
                });
        };

        // Add or update a student
        $scope.saveStudent = function () {

            if ($scope.student.studentId) {

                StudentService.update(
                    $scope.student.studentId,
                    $scope.student
                )
                    .then(function () {
                        $scope.message =
                            "Student updated successfully.";

                        $scope.clearForm();
                        $scope.loadStudents();
                    })
                    .catch(function (error) {
                        $scope.message =
                            "Unable to update student.";
                    });

            } else {

                StudentService.add($scope.student)
                    .then(function () {
                        $scope.message =
                            "Student added successfully.";

                        $scope.clearForm();
                        $scope.loadStudents();
                    })
                    .catch(function (error) {
                        $scope.message =
                            "Unable to add student.";
                    });
            }
        };

        // Load a student's details into the form
        $scope.editStudent = function (student) {

            $scope.student = angular.copy(student);

            $scope.message =
                "Editing student ID: " + student.studentId;
        };

        // Delete a student
        $scope.deleteStudent = function (id) {

            if (!$window.confirm(
                "Are you sure you want to delete this student?")) {
                return;
            }

            StudentService.delete(id)
                .then(function () {
                    $scope.message =
                        "Student deleted successfully.";

                    $scope.loadStudents();
                })
                .catch(function (error) {
                    $scope.message =
                        "Unable to delete student.";
                });
        };

        // Initialize the form and load records
        $scope.clearForm();
        $scope.loadStudents();

    });
