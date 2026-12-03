
app.factory("AuthInterceptor", function ($window) {

    return {
        request: function (config) {

            var token = $window.sessionStorage.getItem("token");

            if (token) {
                config.headers = config.headers || {};
                config.headers.Authorization = "Bearer " + token;
            }

            return config;
        }
    };

});
