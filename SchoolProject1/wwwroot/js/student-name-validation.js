$.validator.addMethod(
    "studentname",
    function (value, element) {

        if (value === "")
            return true;

        return !/\d/.test(value);
    }
);

$.validator.unobtrusive.adapters.add(
    "studentname",
    [],
    function (options) {

        options.rules["studentname"] = true;

        options.messages["studentname"] =
            options.message;
    }
);