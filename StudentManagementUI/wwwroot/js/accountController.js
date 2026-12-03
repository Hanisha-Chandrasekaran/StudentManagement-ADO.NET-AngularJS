
app.controller("AccountController",
    function ($scope, $http, $window) {

        var apiUrl = "https://localhost:7214/api/account";

        $scope.isLoggedIn = false;
        $scope.message = "";

        $scope.registerData = {
            name: "",
            dob: "",
            designation: "Student",
            email: "",
            password: ""
        };

        $scope.loginData = {
            email: "",
            password: ""
        };

        // Restore an existing login session
        function restoreSession() {
            var token = $window.sessionStorage.getItem("token");

            if (token) {
                $scope.isLoggedIn = true;
                $scope.loggedInName =
                    $window.sessionStorage.getItem("name");

                $scope.designation =
                    $window.sessionStorage.getItem("designation");
            }
        }

        // Register account
        $scope.register = function () {

            $http.post(apiUrl + "/register", $scope.registerData)
                .then(function (response) {

                    $scope.message =
                        "Registration successful. Please log in.";

                    $scope.registerData = {
                        name: "",
                        dob: "",
                        designation: "Student",
                        email: "",
                        password: ""
                    };

                })
                .catch(function (error) {

                    $scope.message =
                        error.data || "Registration failed.";

                });
        };

        // Login account
        $scope.login = function () {

            $http.post(apiUrl + "/login", $scope.loginData)
                .then(function (response) {

                    $window.sessionStorage.setItem(
                        "token", response.data.token);

                    $window.sessionStorage.setItem(
                        "name", response.data.name);

                    $window.sessionStorage.setItem(
                        "designation", response.data.designation);

                    $scope.isLoggedIn = true;
                    $scope.loggedInName = response.data.name;
                    $scope.designation = response.data.designation;

                    $scope.message = "Login successful.";

                    $scope.loginData = {
                        email: "",
                        password: ""
                    };

                })
                .catch(function (error) {

                    $scope.message =
                        error.data || "Invalid email or password.";

                });
        };

        // Logout account
        $scope.logout = function () {

            $window.sessionStorage.removeItem("token");
            $window.sessionStorage.removeItem("name");
            $window.sessionStorage.removeItem("designation");

            $scope.isLoggedIn = false;
            $scope.loggedInName = "";
            $scope.designation = "";
            $scope.message = "You have logged out.";

        };

        restoreSession();

    });
