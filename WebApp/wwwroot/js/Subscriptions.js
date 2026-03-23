var subscriptions = function () {
    const controller = 'Subscription';
    var dt;

    var initDataTable = function () {
        // Get base config from shared module
        const config = SubscriptionsShared.getDataTableConfig("SearchForm", controller);

        config.columns.splice(1, 0, ...[
            {
                data: "fullName",
                name: "StudentProfile.ApplicationUser.FullName",
                autowidth: true,
                render: function (data, type, row) {
                    const studentId = row.studentProfileId;
                    return `<a href="/Admin/Student/Details/${studentId}" class="fw-bolder text-gray-800 text-hover-primary">${data}</a>`;
                }
            },
            {
                data: "phoneNumber",
                name: "StudentProfile.ApplicationUser.PhoneNumber",
                autowidth: true
            },
            {
                data: null,
                name: "Course.Name",
                autowidth: true,
                render: function (data, type, row) {
                    return `${row.name} - ${row.stage.name ?? ""} - ${row.semester === 1 || row.semester === "First" ? Messages.FirstSemester : Messages.SecondSemester}`;
                }
            }
        ]);

        // Add row callback and specific configuration
        config.rowCallback = function (row, data, index) {
            $(row).on("dblclick", function () {
                openDetailsPage(data.id);
            });
        };

        dt = $("#Subscriptions").DataTable(config);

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

    var ToggleSubscription = function () {

        $(".btnToggleSubscription").off("click").on("click", function () {
            const button = $(this);
            const id = button.data("id");
            const isActive = button.data("is-active") === true || button.data("is-active") === "true";

            // حدد الأكشن المناسب
            const actionUrl = isActive
                ? `/Admin/Subscription/Cancel`
                : `/Admin/Subscription/Activate`;

            button.attr("data-kt-indicator", "on");
            button.prop("disabled", true);

            $.post(actionUrl, { id }, function (result) {
                if (result.success) {
                    // تبديل الحالة
                    const nowActive = !isActive;

                    // تبديل اللون
                    button.toggleClass("btn-success btn-light")
                        .data("is-active", nowActive);

                    // تبديل النص
                    const label = button.find(".indicator-label");
                    label.text(nowActive ? Messages.Active : Messages.Activate);

                    // تبديل الأيقونة
                    const icon = button.find(".icon-active");
                    icon.toggleClass("d-none", !nowActive);

                    document.getElementById('subscription-status').innerText = nowActive ? Messages.Active : Messages.Cancelled;
                    document.getElementById('subscription-status').className = nowActive ? "badge badge-light-success fs-6" : "badge badge-light-dark fs-6";

                    toastr.success(Messages.AlertMessage, result.message);
                } else {
                    toastr.error(Messages.AlertMessage, result.message);
                }

                button.removeAttr("data-kt-indicator");
                button.prop("disabled", false);
            });
        });
    };

    return {
        init: function () {
            initDataTable();
            searchForm();
            viewPaymentProofModal();
            ToggleSubscription();
        }
    }
}();