
describe("StudentController Tests", function () {
    var $controller;
    var $rootScope;
    var scope;
    var StudentService;
    var $q;
    var $window;

    beforeEach(angular.mock.module("studentApp"));

    beforeEach(angular.mock.inject(function (
        _$controller_,
        _$rootScope_,
        _$q_,
        _$window_
    ) {
        $controller = _$controller_;
        $rootScope = _$rootScope_;
        $q = _$q_;
        $window = _$window_;

        $window.sessionStorage.clear();
        $window.sessionStorage.setItem("designation", "Teacher");

        StudentService = {
            getAll: jasmine.createSpy("getAll"),
            add: jasmine.createSpy("add"),
            update: jasmine.createSpy("update"),
            delete: jasmine.createSpy("delete")
        };

        StudentService.getAll.and.returnValue(
            $q.when({ data: [] })
        );

        scope = $rootScope.$new();

        $controller("StudentController", {
            $scope: scope,
            StudentService: StudentService
        });

        scope.$digest();
    }));

    it("should load student records successfully", function () {
        var students = [
            {
                studentId: 1,
                name: "Arun",
                age: 21,
                email: "arun@gmail.com",
                course: "Computer Science"
            }
        ];

        StudentService.getAll.and.returnValue(
            $q.when({ data: students })
        );

        scope.loadStudents();
        scope.$digest();

        expect(scope.students.length).toBe(1);
        expect(scope.students[0].name).toBe("Arun");
    });

    it("should handle API failure while loading students", function () {
        StudentService.getAll.and.returnValue(
            $q.reject({ status: 500 })
        );

        scope.loadStudents();
        scope.$digest();

        expect(scope.message).toBe(
            "Unable to load student records."
        );
    });

    it("should show session expired for unauthorized response", function () {
        StudentService.getAll.and.returnValue(
            $q.reject({ status: 401 })
        );

        scope.loadStudents();
        scope.$digest();

        expect(scope.message).toBe(
            "Session expired. Please log in again."
        );
    });

    it("should identify the Teacher role", function () {
        expect(scope.designation).toBe("Teacher");
    });

    it("should identify the Student role", function () {
        $window.sessionStorage.setItem("designation", "Student");

        var studentScope = $rootScope.$new();

        $controller("StudentController", {
            $scope: studentScope,
            StudentService: StudentService
        });

        expect(studentScope.designation).toBe("Student");
    });
});
