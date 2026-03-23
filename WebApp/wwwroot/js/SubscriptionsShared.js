// SubscriptionsShared.js - Common functionality for Subscriptions and SubscriptionsCourse and SubscriptionsStudent
var SubscriptionsShared = (function () {

    // Common DataTable configuration
    var getDataTableConfig = function (searchFormId, controller) {
        return {
            processing: true,
            serverSide: true,
            autoWidth: false,
            ajax: {
                url: `/Admin/${controller}/GetAll`,
                type: "POST",
                datatype: "json",
                data: { "search[value]": serializeArrayToObject(searchFormId) },
            },
            order: [[1, "asc"]],
            columnDefs: [
                {
                    targets: [0],
                    visible: true,
                    searchable: false,
                },
            ],
            columns: [
                {
                    width: "5%",
                    render: function (data, type, row, meta) {
                        return meta.settings._iDisplayStart + meta.row + 1;
                    },
                    orderable: false,
                },
                // Custom Columns will be here
                {
                    data: "mainPaymentMethod", name: "MainPaymentMethod", autowidth: true,
                    render: function (data, type, row) {
                        switch (row.mainPaymentMethod) {
                            case "LocalBankTransfer":
                                return `<div class="d-flex align-items-center gap-2">
                                            <span class="svg-icon svg-icon-2 text-dark">
                                                <!-- أيقونة التحويل البنكي -->
                                                <svg xmlns="http://www.w3.org/2000/svg" width="24" height="24" viewBox="0 0 24 24" fill="none">
                                                    <path opacity="0.3" d="M14 3V20H2V3C2 2.4 2.4 2 3 2H13C13.6 2 14 2.4 14 3ZM11 13V11C11 9.7 10.2 8.59995 9 8.19995V7C9 6.4 8.6 6 8 6C7.4 6 7 6.4 7 7V8.19995C5.8 8.59995 5 9.7 5 11V13C5 13.6 4.6 14 4 14V15C4 15.6 4.4 16 5 16H11C11.6 16 12 15.6 12 15V14C11.4 14 11 13.6 11 13Z" fill="currentColor"/>
                                                    <path d="M2 20H14V21C14 21.6 13.6 22 13 22H3C2.4 22 2 21.6 2 21V20ZM9 3V2H7V3C7 3.6 7.4 4 8 4C8.6 4 9 3.6 9 3ZM6.5 16C6.5 16.8 7.2 17.5 8 17.5C8.8 17.5 9.5 16.8 9.5 16H6.5ZM21.7 12C21.7 11.4 21.3 11 20.7 11H17.6C17 11 16.6 11.4 16.6 12C16.6 12.6 17 13 17.6 13H20.7C21.2 13 21.7 12.6 21.7 12ZM17 8C16.6 8 16.2 7.80002 16.1 7.40002C15.9 6.90002 16.1 6.29998 16.6 6.09998L19.1 5C19.6 4.8 20.2 5 20.4 5.5C20.6 6 20.4 6.60005 19.9 6.80005L17.4 7.90002C17.3 8.00002 17.1 8 17 8ZM19.5 19.1C19.4 19.1 19.2 19.1 19.1 19L16.6 17.9C16.1 17.7 15.9 17.1 16.1 16.6C16.3 16.1 16.9 15.9 17.4 16.1L19.9 17.2C20.4 17.4 20.6 18 20.4 18.5C20.2 18.9 19.9 19.1 19.5 19.1Z" fill="currentColor"/>
                                                </svg>
                                            </span>
                                            <span class="fw-semibold">${Messages.BankTransfer}</span>
                                        </div>`;
                            case "Lahza":
                                return `<div class="d-flex align-items-center gap-2">
                                            <span class="svg-icon svg-icon-2 text-dark">
                                                <!-- أيقونة البطاقة -->
                                                <svg xmlns="http://www.w3.org/2000/svg" width="24" height="24" fill="none"><path d="M22 7H2V11H22V7Z" fill="currentColor"/><path opacity="0.3" d="M21 19H3C2.4 19 2 18.6 2 18V6C2 5.4 2.4 5 3 5H21C21.6 5 22 5.4 22 6V18C22 18.6 21.6 19 21 19ZM14 14C14 13.4 13.6 13 13 13H5C4.4 13 4 13.4 4 14C4 14.6 4.4 15 5 15H13C13.6 15 14 14.6 14 14ZM16 15.5C16 16.3 16.7 17 17.5 17H18.5C19.3 17 20 16.3 20 15.5C20 14.7 19.3 14 18.5 14H17.5C16.7 14 16 14.7 16 15.5Z" fill="currentColor"/></svg>
                                            </span>
                                            <span class="fw-semibold">${Messages.BankCards}</span>
                                        </div>`;
                            default:
                                return ``;
                        }

                    }
                },
                {
                    data: "mainPaymentStatus", name: "MainPaymentStatus", autowidth: true,
                    render: function (data, type, row) {
                        switch (row.mainPaymentStatus) {
                            case "Pending":
                                return `<span class="badge badge-light fs-6">${Messages.PaymentPending}</span>`;
                            case "Processing":
                                return `<span class="badge badge-light-warning fs-6">${Messages.PaymentProcessing}</span>`;
                            case "AwaitingReview":
                                return `<span class="badge badge-light-warning fs-6">${Messages.AwaitingConfirmation}</span>`;
                            case "Paid":
                                return `<span class="badge badge-light-success fs-6">${Messages.PaymentPaid}</span>`;
                            case "Failed":
                                return `<span class="badge badge-light-danger fs-6">${Messages.PaymentFailed}</span>`;
                            case "Rejected":
                                return `<span class="badge badge-light-danger fs-6">${Messages.PaymentRejected}</span>`;
                            default:
                                return ``;
                        }
                    }
                },
                {
                    data: "activateSubscriptionDate", name: "ActivateSubscriptionDate", autowidth: true,
                    render: function (data, type, row) {
                        if (data) {
                            return '<span>' + data.split('T')[0] + '</span>';
                        }
                        return '';
                    }
                },
                {
                    data: "expiryDate", name: "ExpiryDate", autowidth: true,
                    render: function (data, type, row) {
                        if (data) {
                            return '<span>' + data.split('T')[0] + '</span>';
                        }
                        return '';
                    }
                },
                {
                    data: "subscriptionStatus", name: "SubscriptionStatus", autowidth: true, width: "6%",
                    render: function (data, type, row) {
                        switch (row.subscriptionStatus) {
                            case "PendingPayment": // PendingPayment
                                return `<span class="badge badge-light-warning fs-6">${Messages.SubscriptionPending}</span>`;
                            case "Active": // Active
                                return `<span class="badge badge-light-success fs-6">${Messages.Active}</span>`;
                            case "Expired": // Expired
                                return `<span class="badge badge-light fs-6">${Messages.Expired}</span>`;
                            case "Rejected": // Rejected
                                return `<span class="badge badge-light-danger fs-6">${Messages.Rejected}</span>`;
                            case "Cancelled": // Cancelled
                                return `<span class="badge badge-light-dark fs-6">${Messages.Cancelled}</span>`;
                            case "Failed": // Failed
                                return `<span class="badge badge-light-danger fs-6">${Messages.Failed}</span>`;
                            default:
                                return ``;
                        }
                    }
                },
                { data: "actions", orderable: false, searchable: false, width: "5%" }
            ],
            language: Language,
        };
    };

    // Public API
    return {
        getDataTableConfig: getDataTableConfig
    };
})();

var controller = 'Subscription';

var bindDetailsButtons = function () {
    $(".btnDetails").off("click").on("click", function () {
        const elementId = $(this).attr("element-id");
        openDetailsPage(elementId);
    });
}

// Details Page
var openDetailsPage = function (elementId) {
    if (!elementId) return;
    window.open(`/Admin/${controller}/Details/${elementId}`, '_self');
}

var viewPaymentProofModal = function (dt) {
    $(".viewPaymentProof").off("click").on("click", function () {
        const elementId = $(this).attr("element-id");
        getModal("GetPayment", elementId, dt);
    });
};

var getModal = function (action, elementId, dt) {
    $.ajax({
        url: `/Admin/${controller}/${action}/${elementId}`,
        type: 'GET',
        success: function (result, status, xhr) {
            var contentType = xhr.getResponseHeader("content-type") || "";

            if (contentType.indexOf("application/json") > -1) {
                // الحالة: الرد JSON => رسالة خطأ
                if (!result.success) {
                    toastr.error(result.message);
                }
                return;
            }

            // الحالة: الرد HTML => عرض المودال
            $('#modal-lg .modal-content').html(result);
            $('#modal-lg').modal('show');

            confirmPayment(dt);
            rejectPayment(dt);
        },
        error: function () {
            toastr.error(Messages.AlertMessage, Messages.OperationFailed);
        }
    });
};

// Activate Subscription
var activateSubscription = function (dt) {
    $(".btnActivate").off("click").on("click", function () {
        const id = $(this).attr("element-id");
        postData(`/Admin/${controller}/Activate/${id}`, function () {
            dt.ajax.reload(null, false);
        });
    });
}

// Cancel Subscription
var cancelSubscription = function (dt) {
    $(".btnCancel").off("click").on("click", function () {
        const id = $(this).attr("element-id");
        postData(`/Admin/${controller}/Cancel/${id}`, function () {
            dt.ajax.reload(null, false);
        });
    });
}

var confirmPayment = function (dt) {
    $(".btnConfirm").off("click").on("click", function () {
        const id = $(this).attr("element-id");

        Swal.fire({
            title: '<span class="fw-bolder fs-5">' + Messages.AreYouSure + '</span>',
            text: Messages.ConfirmPaymentText,
            icon: "success",
            buttonsStyling: false,
            showCancelButton: true,
            confirmButtonText: Messages.Confirm,
            cancelButtonText: Messages.Cancel,
            customClass: {
                confirmButton: "btn btn-success",
                cancelButton: 'btn btn-light'
            },
        }).then((result) => {
            if (result.isConfirmed) {
                $.ajax({
                    url: `/Admin/${controller}/ConfirmPayment`,
                    type: "POST",
                    data: { id },
                    success: function (result) {
                        if (result.success) {
                            toastr.success(Messages.AlertMessage, result.message);
                            $('#modal-lg').modal('hide');

                            if (window.location.pathname.startsWith('/Admin/Subscription/Details')) {
                                updateSubscriptionInfo();
                                updatePaymentStatus(id);
                            } else {
                                dt.ajax.reload(null, false);
                            }

                        } else {
                            toastr.error(Messages.AlertMessage, result.message);
                        }
                    },
                    error: function () {
                        toastr.error(Messages.AlertMessage, Messages.OperationFailed);
                    }
                });
            }
        });
    });
};

var rejectPayment = function (dt) {
    $(".btnReject").off("click").on("click", function () {
        const id = $(this).attr("element-id");

        Swal.fire({
            title: '<span class="fw-bolder fs-5">' + Messages.AreYouSure + '</span>',
            text: Messages.RejectPaymentText,
            icon: "error",
            buttonsStyling: false,
            showCancelButton: true,
            confirmButtonText: Messages.Reject,
            cancelButtonText: Messages.Cancel,
            customClass: {
                confirmButton: "btn btn-danger",
                cancelButton: 'btn btn-light'
            },
        }).then((result) => {
            if (result.isConfirmed) {
                $.ajax({
                    url: `/Admin/${controller}/RejectPayment`,
                    type: "POST",
                    data: { id },
                    success: function (result) {
                        if (result.success) {
                            toastr.success(Messages.AlertMessage, result.message);
                            $('#modal-lg').modal('hide');

                            if (window.location.pathname.startsWith('/Admin/Subscription/Details')) {
                                rejectstatus(id);
                            } else {
                                dt.ajax.reload(null, false);
                            }

                        } else {
                            toastr.error(Messages.AlertMessage, result.message);
                        }
                    },
                    error: function () {
                        toastr.error(Messages.AlertMessage, Messages.OperationFailed);
                    }
                });
            }
        });
    });
};

var updateSubscriptionInfo = function () {
    const now = new Date();
    //const utcNow = new Date(now.getTime() + now.getTimezoneOffset() * 60000);
    const palestineNow = new Date(now.toLocaleString("en-US", { timeZone: "Asia/Gaza" }));

    const pad = (n) => n.toString().padStart(2, '0');
    const formatDateOnly = (date) =>
        `${date.getFullYear()}-${pad(date.getMonth() + 1)}-${pad(date.getDate())}`;

    const activatedAt = formatDateOnly(palestineNow);

    const expires = new Date(palestineNow);
    expires.setFullYear(expires.getFullYear() + 1);
    const expiresAt = formatDateOnly(expires);

    document.getElementById('subscription-status').innerText = Messages.Active;
    document.getElementById('subscription-status').className = 'badge badge-light-success fs-6';

    document.getElementById('subscription-activated-at').innerText = activatedAt;
    document.getElementById('subscription-expires-at').innerText = expiresAt;
}

var updatePaymentStatus = function (paymentId) {
    const now = new Date();
    //const utcNow = new Date(now.getTime() + now.getTimezoneOffset() * 60000);
    const palestineNow = new Date(now.toLocaleString("en-US", { timeZone: "Asia/Gaza" }));

    const htmlLang = document.documentElement.lang || 'ar';
    const isArabic = htmlLang.startsWith('ar');
    const locale = isArabic ? 'ar-EG-u-nu-latn' : 'en-US';

    const pad = (n) => n.toString().padStart(2, '0');

    // تنسيق التاريخ: yyyy-MM-dd
    const year = palestineNow.getFullYear();
    const month = pad(palestineNow.getMonth() + 1);
    const day = pad(palestineNow.getDate());
    const formattedDate = `${year}-${month}-${day}`;

    // تنسيق الوقت مع الحفاظ على اللغة
    const timeOptions = { hour: '2-digit', minute: '2-digit', hour12: true };
    const formattedTime = palestineNow.toLocaleTimeString(locale, timeOptions).replace(/:\d{2}$/, '');

    const finalFormatted = `${formattedDate} - ${formattedTime}`;

    document.getElementById(`payment-status-${paymentId}`).innerHTML =
        `<span class="badge badge-light-success fs-6">${Messages.PaymentPaid}</span>`;
    document.getElementById(`payment-date-${paymentId}`).innerText = finalFormatted;
}

var rejectstatus = function (paymentId) {
    // تحديث حالة الاشتراك إلى "مرفوض"
    document.getElementById('subscription-status').innerText = Messages.Rejected;
    document.getElementById('subscription-status').className = 'badge badge-light-danger fs-6';

    // تحديث حالة الدفعة إلى "تم الرفض"
    document.getElementById(`payment-status-${paymentId}`).innerHTML =
        `<span class="badge badge-light-danger fs-6">${Messages.PaymentRejected}</span>`;
}