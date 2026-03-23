var studentDetails = function () {

    var ToggleActivation = function () {

        $(".btnToggleActivation").off("click").on("click", function () {
            const button = $(this);
            const id = button.attr("element-id");

            button.attr("data-kt-indicator", "on");
            button.prop("disabled", true);

            $.post(`/Admin/Student/ToggleActivation/${id}`, function (result) {
                if (result.success) {
                    const wasActive = button.hasClass("btn-success");

                    button.toggleClass("btn-success btn-light");

                    const icon = button.find(".icon-active");
                    icon.toggleClass("d-none", wasActive);

                    const label = button.find(".indicator-label");
                    label.text(wasActive ? Messages.Activate : Messages.Active);

                    const statusBadge = $("#studentStatusBadge");
                    statusBadge.toggleClass("bg-success bg-danger");
                    toastr.success(Messages.AlertMessage, result.message);
                } else {
                    toastr.error(Messages.AlertMessage, result.message);
                }

                button.removeAttr("data-kt-indicator");
                button.prop("disabled", false);
            });
        });
    };

    var TogglePhoneConfirmation = function () {
        $(".btnTogglePhoneConfirmation").off("click").on("click", function () {
            const button = $(this);
            const id = button.attr("element-id");

            button.attr("data-kt-indicator", "on");
            button.prop("disabled", true);

            $.post(`/Admin/Student/TogglePhoneConfirmation/${id}`, function (result) {
                if (result.success) {
                    const wasConfirmed = button.hasClass("btn-success");

                    // تحديث مظهر الزر
                    button.toggleClass("btn-success btn-light");

                    // تبديل عرض الأيقونة
                    const icon = button.find(".icon-confirm");
                    icon.toggleClass("d-none", wasConfirmed);

                    // تحديث النص
                    const label = button.find(".indicator-label");
                    label.text(wasConfirmed ? Messages.ConfirmPhoneNumber : Messages.Confirmed);

                    // تحديث شارة الحالة بجانب الرقم
                    const phoneStatus = $("#phoneStatus");
                    const phoneNumber = phoneStatus.find("span").first().text(); // نفس الرقم الحالي
                    const newBadge = wasConfirmed
                        ? `<span class="badge badge-light-warning fs-7">${Messages.NotConfirmed}</span>`
                        : `<span class="badge badge-light-success fs-7">${Messages.Confirmed}</span>`;

                    phoneStatus.html(`<span class="fw-bolder fs-6 text-gray-800 me-2">${phoneNumber}</span> ${newBadge}`);

                    toastr.success(Messages.AlertMessage, result.message);
                } else {
                    toastr.error(Messages.AlertMessage, result.message);
                }

                // إخفاء مؤشر التحميل
                button.removeAttr("data-kt-indicator");
                button.prop("disabled", false);
            });
        });
    };


    var DeleteStudent = function () {
        $("#DeleteStudent").off("click").on("click", function () {
            const studentId = $(this).attr("element-id");

            deleteFunction(`/Admin/Student/Delete/${studentId}`)
                .then(function (result) {
                    if (result && result.success) {
                        setTimeout(function (result) {
                            window.location.href = `/Admin/Student/Index`;
                        }, 1500);
                    }
                });
        });
    };

    var getAssignSubscriptionModal = function () {
        $(".addSubscription").off("click").on("click", function () {
            const studentId = $(this).attr("element-id");

            $.ajax({
                url: '/Admin/Student/AssignSubscriptionModal',
                type: 'GET',
                data: { studentId },
                success: function (result, status, xhr) {
                    var contentType = xhr.getResponseHeader("content-type") || "";

                    if (contentType.indexOf("application/json") > -1) {
                        if (!result.success) {
                            toastr.error(Messages.AlertMessage, result.message);
                        }
                        return;
                    }

                    $('#modal .modal-content').html(result);
                    $('#modal').modal('show');
                    $("[data-control='select2']").select2({
                        dropdownParent: $("#modal")
                    });

                    submitAssignSubscriptionForm();
                },
                error: function () {
                    toastr.error(Messages.AlertMessage, Messages.OperationFailed);
                }
            });
        });
    };

    var submitAssignSubscriptionForm = function () {
        $("#form").on("submit", function (e) {
            e.preventDefault();
            const form = $(this);
            const data = form.serialize();

            saveOrUpdate('/Admin/Student/AssignSubscription', data, form)
                .then(function (result) {
                    $('#modal').modal('hide');
                    dt.ajax.reload(null, false);
                })
                .catch(function () {
                    return;
                });
        });
    }

    const subscriptionController = 'Subscription';
    var dt;

    var initDataTable = function () {
        // Get base config from shared module
        const config = SubscriptionsShared.getDataTableConfig("SearchForm", subscriptionController);

        config.columns.splice(1, 0, ...[
            {
                data: null, name: "Course.Name", autoWidth: true, autoWidth: true,
                render: function (data, type, row) {
                    const courseId = row.courseId;
                    return `<a href="/Admin/Course/Details/${courseId}" class="fw-bolder text-gray-800  text-hover-primary">
                        ${row.name} -  ${row.stage.name ?? ""} - ${row.semester === 1 || row.semester === "First" ? Messages.FirstSemester : Messages.SecondSemester}
                        </a>`;
                }
            },
            { data: "teacherName", name: "Course.TeacherName", autowidth: true }
        ]);

        // Add row callback and specific configuration
        config.rowCallback = function (row, data, index) {
            $(row).on("dblclick", function () {
                openDetailsPage(data.id);
            });
        };

        dt = $("#StudentSubscriptions").DataTable(config);

        dt.on("draw", function () {
            KTMenu.createInstances();
            bindDetailsButtons();
            viewPaymentProofModal(dt);
            activateSubscription(dt);
            cancelSubscription(dt);
        });
    };

    // search funcation
    var searchForm = function () {
        search("#searchInput", "#clearSearchBtn", ".btnSearch", function () {
            dt.destroy();
            initDataTable();
        });
    };

    return {
        init: function () {
            ToggleActivation();
            TogglePhoneConfirmation();
            DeleteStudent();

            // Student Subscriptions
            getAssignSubscriptionModal();
            initDataTable();
            searchForm();
        }
    }
}();