
var app = angular.module("studentApp", []);

app.config(function ($httpProvider) {
    $httpProvider.interceptors.push("AuthInterceptor");
});
