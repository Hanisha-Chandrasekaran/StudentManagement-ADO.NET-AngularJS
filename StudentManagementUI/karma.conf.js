
module.exports = function (config) {
    config.set({
        frameworks: ["jasmine"],

        files: [
            "node_modules/angular/angular.js",
            "node_modules/angular-mocks/angular-mocks.js",
            "wwwroot/js/app.js",
            "wwwroot/js/authInterceptor.js",
            "wwwroot/js/accountController.js",
            "wwwroot/js/studentService.js",
            "wwwroot/js/studentController.js",
            "tests/**/*.spec.js"
        ],

        browsers: ["Chrome"],
        singleRun: true,

        reporters: ["progress"]
    });
};
