var notifications = function () {
    const controller = 'Notification';

    var submitNotificationForm = function () {
        $("#createForm").on("submit", function (e) {
            e.preventDefault();

            const form = $(this);
            const url = `/Admin/${controller}/Create/`;
            const data = form.serialize();

            saveOrUpdate(url, data, form)
                .then(function (result) {
                    form[0].reset(); // DOM reset
                    form.find('select').val('').trigger('change');
                })
                .catch(function () {
                    return;
                });
        });
    }

    function toggleCourseDropdown() {
        const sendTo = $('#sendToSelect').val();
        const courseDropdownWrapper = $('#courseDropdownWrapper');
        const imageLinkWrapper = $('#imageLinkWrapper');

        if (sendTo === "2") {
            courseDropdownWrapper.removeClass('d-none');
            imageLinkWrapper.addClass('d-none');
        } else {
            courseDropdownWrapper.addClass('d-none');
            imageLinkWrapper.removeClass('d-none');
        }
    }

    var clearForm = function () {
        $('#btnClearForm').on('click', function () {
            const form = $('#createForm')[0];
            form.reset();
            $('#createForm').find('select').val('').trigger('change');
        });
    }

    return {
        init: function () {
            toggleCourseDropdown();
            submitNotificationForm();
            clearForm();
            $('#sendToSelect').on('change', toggleCourseDropdown);
        }
    };
}();
