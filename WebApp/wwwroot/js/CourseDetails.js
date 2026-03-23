var courseDetails = function () {
    const controller = 'Subscription';
    var dt;

    var initDataTable = function () {
        // Get base config from shared module
        const config = SubscriptionsShared.getDataTableConfig("SearchForm", controller);

        config.columns.splice(1, 0, ...[
            {
                data: "fullName", name: "StudentProfile.ApplicationUser.FullName", autowidth: true,
                render: function (data, type, row) {
                    const studentId = row.studentProfileId;

                    return `<a href="/Admin/Student/Details/${studentId}" class="fw-bolder text-gray-800  text-hover-primary">${data}</a>`;
                }
            },
            { data: "phoneNumber", name: "StudentProfile.ApplicationUser.PhoneNumber", autowidth: true }
        ]);

        // Add row callback and specific configuration
        config.rowCallback = function (row, data, index) {
            $(row).on("dblclick", function () {
                openDetailsPage(data.id);
            });
        };

        dt = $("#CourseSubscriptions").DataTable(config);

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
            initDataTable();
            searchForm();
        }
    }
}();