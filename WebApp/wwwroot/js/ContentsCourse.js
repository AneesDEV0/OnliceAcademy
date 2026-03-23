// ContentsCourse.js - Refactored to use ContentsShared
var contentsCourse = (function () {
    const controller = "Content";
    var dt;

    var initDataTable = function () {
        // Get base configuration from shared module
        var config = ContentsShared.getDataTableConfig("ContentsSearchForm", controller);

        // ContentsCourse.js doesn't have the course.name column, so we use the base config as-is

        // Add the double-click row callback specific to ContentsCourse
        config.rowCallback = function (row, data, index) {
            $(row).on("dblclick", function () {
                getModal("EditModal", data.id, "edit");
            });
        };

        dt = $("#Contents").DataTable(config);

        dt.on("draw", function () {
            KTMenu.createInstances(); // init KTMenu
            ContentsShared.bindDeleteElement(dt, controller);
            ContentsShared.bindEditModal(getModal);
        });
    };

    // Use shared search functionality
    var searchForm = function () {
        ContentsShared.initSearchForm(
            "#searchInput",
            "#clearSearchBtn",
            ".btnSearch",
            function () {
                dt.destroy();
                initDataTable();
            });
    };

    // open create modal
    var openCreateModal = function () {
        $(".openModal").off("click").on("click", function () {
            const courseId = getCourseIdFromUrl();
            if (!courseId || courseId <= 0) {
                toastr.warning(Messages.AlertMessage, Messages.PleaseSelectCourseFirst);
                return;
            }

            getModal("CreateModal", null, "create");
        });
    };

    const getCourseIdFromUrl = function () {
        const urlParts = window.location.pathname.split('/');
        const courseId = parseInt(urlParts[urlParts.length - 1]);
        return isNaN(courseId) ? 0 : courseId;
    };

    // get Create/Edit Modal
    var getModal = function (action, elementId, mode) {
        let url = "";
        if (mode === "edit") {
            url = `/Admin/${controller}/${action}/${elementId}?isCourseContext=true`;
        } else {
            const courseId = getCourseIdFromUrl();
            url = `/Admin/${controller}/${action}?courseId=${courseId}`;
        }

        $.ajax({
            url: url,
            type: "GET",
            success: function (result, status, xhr) {
                var contentType = xhr.getResponseHeader("content-type") || "";
                if (contentType.indexOf("application/json") > -1) {
                    if (!result.success) {
                        toastr.error(Messages.AlertMessage, result.message);
                    }
                    return;
                }

                // Use shared modal setup
                ContentsShared.setupModal(result, getModal);

                // Initialize modal inputs and bind form submission
                ContentsShared.initModalInputs();
                ContentsShared.bindContentTypeFields();
                ContentsShared.bindSubmitForm(dt, controller, mode);
            },
            error: function () {
                toastr.error(Messages.AlertMessage, Messages.OperationFailed);
            },
        });
    };

    return {
        init: function () {
            initDataTable();
            searchForm();
            openCreateModal();
        }
    };
})();