var bankAccountInfo = function () {
    const controller = 'BankAccountInfo';

    var openUpdateModal = function () {
        $(".openModal").off("click").on("click", function () {
            getModal();
        });
    };

    var getModal = function () {
        $.ajax({
            url: `/Admin/${controller}/UpdateModal`,
            type: 'GET',
            success: function (result, status, xhr) {
                var contentType = xhr.getResponseHeader("content-type") || "";

                if (contentType.indexOf("application/json") > -1) {
                    // الحالة: الرد JSON => رسالة خطأ
                    if (!result.success) {
                        toastr.error(Messages.AlertMessage, result.message);
                    }
                    return;
                }

                // الحالة: الرد HTML => عرض المودال
                $('#modal-lg .modal-content').html(result);
                $('#modal-lg').modal('show');
                $('#modal-lg').on('shown.bs.modal', function () {
                    $('input[type="text"]:first', this).focus();
                });

                submitForm();
            },
            error: function () {
                toastr.error(Messages.AlertMessage, Messages.OperationFailed);
            }
        });
    };

    // submit funcation
    var submitForm = function () {
        $("#form").on("submit", function (e) {
            e.preventDefault();
            const form = $(this);
            const data = form.serialize();

            saveOrUpdate(`/Admin/${controller}/Update/`, data, form)
                .then(function (result) {
                    $('#modal-lg').modal('hide');
                    setTimeout(function () {
                        location.reload();
                    }, 500);
                })
                .catch(function () {
                    return;
                });
        });
    };

    return {
        init: function () {
            openUpdateModal();
        }
    }
}();