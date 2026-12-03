
describe("AccountController Tests", function () {
    var $controller;
    var $rootScope;
    var $httpBackend;
    var $window;
    var scope;

    beforeEach(angular.mock.module("studentApp"));

    beforeEach(angular.mock.inject(function (
        _$controller_,
        _$rootScope_,
        _$httpBackend_,
        _$window_
    ) {
        $controller = _$controller_;
        $rootScope = _$rootScope_;
        $httpBackend = _$httpBackend_;
        $window = _$window_;

        $window.sessionStorage.clear();

        scope = $rootScope.$new();

        $controller("AccountController", {
            $scope: scope
        });
    }));

    afterEach(function () {
        $httpBackend.verifyNoOutstandingExpectation();
        $httpBackend.verifyNoOutstandingRequest();
    });

    it("should register successfully", function () {
        $httpBackend.expectPOST(
            "https://localhost:7214/api/account/register"
        ).respond(200, { message: "Registered" });

        scope.register();
        $httpBackend.flush();

        expect(scope.message).toBe(
            "Registration successful. Please log in."
        );
    });

    it("should show registration failure", function () {
        $httpBackend.expectPOST(
            "https://localhost:7214/api/account/register"
        ).respond(400, "Registration failed");

        scope.register();
        $httpBackend.flush();

        expect(scope.message).toBe("Registration failed");
    });

    it("should login successfully and store the token", function () {
        $httpBackend.expectPOST(
            "https://localhost:7214/api/account/login"
        ).respond(200, {
            token: "test-token",
            name: "Test Teacher",
            designation: "Teacher"
        });

        scope.login();
        $httpBackend.flush();

        expect(scope.isLoggedIn).toBe(true);
        expect(scope.loggedInName).toBe("Test Teacher");
        expect($window.sessionStorage.getItem("token"))
            .toBe("test-token");
    });

    it("should show login failure", function () {
        $httpBackend.expectPOST(
            "https://localhost:7214/api/account/login"
        ).respond(401, "Invalid email or password.");

        scope.login();
        $httpBackend.flush();

        expect(scope.message).toBe("Invalid email or password.");
        expect(scope.isLoggedIn).toBe(false);
    });
});
