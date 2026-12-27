$.validator.addMethod(
    "namevalidation",
    function (value, element) {

        if (value.length < 3)
            return false;

        if (value.toLowerCase().includes("zz"))
            return false;

        return true;
    }
);

$.validator.unobtrusive.adapters.add(
    "namevalidation",
    [],
    function (options) {

        options.rules["namevalidation"] = true;

        options.messages["namevalidation"] =
            options.message;
    }
);