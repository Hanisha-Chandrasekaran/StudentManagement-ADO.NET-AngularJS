
describe("StudentService HTTP Tests", function () {

    var StudentService;
    var $httpBackend;
    var apiUrl = "https://localhost:7214/api/students";

    beforeEach(module("studentApp"));

    beforeEach(inject(function (_StudentService_, _$httpBackend_, $window) {
        StudentService = _StudentService_;
        $httpBackend = _$httpBackend_;

        // Ensure no old JWT token affects the tests.
        $window.sessionStorage.removeItem("token");
    }));

    afterEach(function () {
        $httpBackend.verifyNoOutstandingExpectation();
        $httpBackend.verifyNoOutstandingRequest();
    });

    it("should retrieve all students successfully", function () {

        var students = [
            {
                studentId: 1,
                name: "Arun",
                age: 21,
                email: "arun@test.com",
                course: "CSE"
            }
        ];

        $httpBackend.expectGET(apiUrl).respond(200, students);

        var result;

        StudentService.getAll().then(function (response) {
            result = response.data;
        });

        $httpBackend.flush();

        expect(result.length).toBe(1);
        expect(result[0].name).toBe("Arun");
    });

    it("should add a student successfully", function () {

        var student = {
            name: "Priya",
            age: 22,
            email: "priya@test.com",
            course: "IT"
        };

        $httpBackend.expectPOST(apiUrl, student)
            .respond(200, "Student added");

        var status;

        StudentService.add(student).then(function (response) {
            status = response.status;
        });

        $httpBackend.flush();

        expect(status).toBe(200);
    });

    it("should update a student successfully", function () {

        var student = {
            studentId: 1,
            name: "Arun Updated",
            age: 22,
            email: "arun@test.com",
            course: "CSE"
        };

        $httpBackend.expectPUT(apiUrl + "/1", student)
            .respond(200, "Student updated");

        var status;

        StudentService.update(1, student).then(function (response) {
            status = response.status;
        });

        $httpBackend.flush();

        expect(status).toBe(200);
    });

    it("should delete a student successfully", function () {

        $httpBackend.expectDELETE(apiUrl + "/1")
            .respond(200, "Student deleted");

        var status;

        StudentService.delete(1).then(function (response) {
            status = response.status;
        });

        $httpBackend.flush();

        expect(status).toBe(200);
    });

    it("should handle an API failure", function () {

        $httpBackend.expectGET(apiUrl)
            .respond(500, "Server error");

        var errorStatus;

        StudentService.getAll().catch(function (error) {
            errorStatus = error.status;
        });

        $httpBackend.flush();

        expect(errorStatus).toBe(500);
    });

});
