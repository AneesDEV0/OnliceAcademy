$(document).ready(function () {
    const $form = $("#resetPasswordForm");
    if (!$form.length) {
        return;
    }

    const $validationBox = $form.find(".validation");
    const $submitBtn = $form.find("button[type='submit']");
    const $spinner = $submitBtn.find(".reset-spinner");
    const $successAlert = $("#resetPasswordSuccess");

    hideSuccess();

    $form.on("submit", function (e) {
        e.preventDefault();

        clearValidationMessages($form);
        hideSuccess();

        $submitBtn.prop("disabled", true);
        $spinner.removeClass("d-none");

        $.ajax({
            url: '/Account/ResetPassword',
            type: 'POST',
            data: $form.serialize(),
            success: function (res) {
                if (res.success) {
                    showSuccess(res.message);
                    setTimeout(function () {
                        window.location.href = res.redirectUrl || '/Account/Login';
                    }, 2000);
                } else {
                    showValidationErrors($form, res.errors || res.message);
                    resetButton();
                }
            },
            error: function (xhr) {
                handleAjaxError(xhr);
                resetButton();
            }
        });
    });

    function showSuccess(message) {
        $successAlert
            .removeClass("d-none")
            .text(message || Messages.OprationSuccessfully || "");
    }

    function hideSuccess() {
        $successAlert.addClass("d-none");
    }

    function resetButton() {
        $submitBtn.prop("disabled", false);
        $spinner.addClass("d-none");
    }

    window.hideValidationBox = function () {
        $validationBox.addClass("d-none").empty();
    };
});

function clearValidationMessages(form) {
    form.find(".validation").empty().removeClass("d-block").addClass("d-none");
}

function showValidationErrors(form, errors) {
    let html = "";
    if (Array.isArray(errors)) {
        html += `<ul class='list-unstyled mb-0 p-3'>`;
        errors.forEach(err => {
            html += `<li>${err}</li>`;
        });
        html += `</ul>`;
    } else if (errors) {
        html = `<div class='p-3'>${errors}</div>`;
    }

    const closeBtn = `
        <button type="button" class="close-btn btn btn-icon position-absolute top-0 end-0 m-2" onclick="hideValidationBox()">
            <i class="bi bi-x fs-1 text-danger"></i>
        </button>`;

    form.find(".validation").removeClass("d-none").addClass("d-block").html(html + closeBtn);
}

function handleAjaxError(xhr) {
    try {
        const response = JSON.parse(xhr.responseText);
        if (response && response.message) {
            toastr.error(Messages.AlertMessage, response.message);
        } else {
            toastr.error(Messages.AlertMessage, Messages.NetworkError);
        }
    } catch (e) {
        toastr.error(Messages.AlertMessage, Messages.NetworkError);
    }
}

