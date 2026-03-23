// Contents.js - Refactored to use ContentsShared
var contents = (function () {
    const controller = "Content";
    var dt;

    var initDataTable = function () {
        // Get base config from shared module
        const config = ContentsShared.getDataTableConfig("SearchForm", controller);

        // Add the course.name column that's unique to Contents.js
        config.columns.splice(4, 0, { data: "course.name", name: "course.name", autowidth: true });

        // Add row callback and specific configuration
        config.rowCallback = function (row, data, index) {
            $(row).on("dblclick", function () {
                getModal("EditModal", data.id, "edit");
            });
        };

        dt = $("#Contents").DataTable(config);

        dt.on("draw", function () {
            KTMenu.createInstances();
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

    // Open create modal - specific to Contents.js
    var openCreateModal = function () {
        $(".openModal")
            .off("click")
            .on("click", function () {
                getModal("CreateModal", null, "create");
            });
    };

    // Get Create/Edit Modal - Contents.js specific implementation
    var getModal = function (action, elementId, mode) {
        $.ajax({
            url: elementId !== null
                ? `/Admin/${controller}/${action}/${elementId}/`
                : `/Admin/${controller}/${action}`,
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

                // Contents.js specific modal initialization
                const modalBlockElement = document.querySelector("#modal-xl .modal-body.block_ui");
                let blockModal = null;

                if (modalBlockElement) {
                    blockModal = KTBlockUI.getInstance(modalBlockElement);
                    if (!blockModal) {
                        blockModal = new KTBlockUI(modalBlockElement, {
                            message: `<div class="blockui-message"><span class="spinner-border text-primary"></span>${Messages.Loading}</div>`,
                        });
                    }
                }

                // Contents.js specific bindings
                ContentsShared.initModalInputs();
                bindCategoryCoursesCascade(blockModal);
                bindCourseModulesCascade(blockModal);
                ContentsShared.bindContentTypeFields();
                submitForm(mode);

                if (mode === "edit") {
                    preselectCascadingDropdowns(blockModal);
                }
            },
            error: function () {
                toastr.error(Messages.AlertMessage, Messages.OperationFailed);
            },
        });
    };

    // Submit form - use shared functionality
    var submitForm = function (mode) {
        ContentsShared.bindSubmitForm(dt, controller, mode);
    };

    // Contents.js specific - category courses cascade
    var bindCategoryCoursesCascade = function (blockModal) {
        $("#selectedCategoryId").on("change", function () {
            const categoryId = $(this).val();
            const courseLabel = $("#localizedCourseLabel").data("course-label") || "Course";

            $("#CourseId")
                .empty()
                .append(`<option value="">${courseLabel}</option>`);
            $("#ModuleId")
                .empty()
                .append(`<option value="">${$("#localizedModuleLabel").data("module-label")}</option>`);

            if (!categoryId) {
                return;
            }

            blockModal.block();

            return $.ajax({
                url: `/Admin/${controller}/GetCoursesByCategory?categoryId=${categoryId}`,
                type: "GET",
                success: function (data) {
                    data.forEach((course) => {

                        $("#CourseId").append(
                            `<option value="${course.id}">${course.name} - ${course.categoryName}</option>`
                        );
                    });
                },
                error: function () {
                    toastr.error(Messages.AlertMessage, Messages.OperationFailed);
                },
                complete: function () {
                    blockModal.release();
                },
            });
        });
    };

    // Contents.js specific - course modules cascade
    var bindCourseModulesCascade = function (blockModal) {
        $("#CourseId").on("change", function () {
            const courseId = $(this).val();
            const moduleLabel = $("#localizedModuleLabel").data("module-label") || "Module";

            $("#ModuleId").empty().append(`<option value="">${moduleLabel}</option>`);

            if (!courseId) return;

            blockModal.block();

            return $.ajax({
                url: `/Admin/${controller}/GetModulesByCourse?courseId=${courseId}`,
                type: "GET",
                success: function (data) {
                    data.forEach((module) => {
                        $("#ModuleId").append(`<option value="${module.id}">${module.moduleTitle}</option>`);
                    });
                },
                error: function () {
                    toastr.error(Messages.AlertMessage, Messages.OperationFailed);
                },
                complete: function () {
                    blockModal.release();
                },
            });
        });
    };

    // Contents.js specific - preselect cascading dropdowns for edit mode
    var preselectCascadingDropdowns = async function (blockModal) {
        const selectedCategoryId = $("#selectedCategoryIdHidden").val();
        const selectedCourseId = $("#selectedCourseIdHidden").val();
        const selectedModuleId = $("#selectedModuleIdHidden").val();

        if (!selectedCategoryId || !selectedCourseId) return;

        blockModal.block();

        try {
            $("#selectedCategoryId").val(selectedCategoryId).trigger("change.select2");

            const courses = await $.ajax({
                url: `/Admin/Content/GetCoursesByCategory?categoryId=${selectedCategoryId}`,
                type: "GET",
            });

            const courseSelect = $("#CourseId");
            courseSelect.empty();
            courseSelect.append($("<option>").val("").text("اختر المادة"));

            courses.forEach((course) => {
                const isSelected = course.id == selectedCourseId;
                courseSelect.append(
                    $("<option>")
                        .val(course.id)
                        .text(`${course.name} - ${course.categoryName}`)
                        .prop("selected", isSelected)
                );
            });

            if (selectedModuleId) {
                const modules = await $.ajax({
                    url: `/Admin/Content/GetModulesByCourse?courseId=${selectedCourseId}`,
                    type: "GET",
                });

                const moduleSelect = $("#ModuleId");
                moduleSelect.empty();
                moduleSelect.append($("<option>").val("").text("اختر الوحدة"));

                modules.forEach((module) => {
                    const isSelected = module.id == selectedModuleId;
                    moduleSelect.append(
                        $("<option>")
                            .val(module.id)
                            .text(module.moduleTitle)
                            .prop("selected", isSelected)
                    );
                });
            }
        } catch (err) {
            toastr.error(Messages.AlertMessage, "حدث خطأ أثناء تحميل البيانات");
        } finally {
            blockModal.release();
        }
    };

    // Filter modules by selected course
    var filterModules = function () {
        const $courseSelect = $('select[name="CourseId"]');
        const $moduleSelect = $('select[name="ModuleId"]');

        const allModuleOptions = $moduleSelect.find('option').clone(); // Backup original list

        $courseSelect.on('change', function () {
            const selectedCourseId = $(this).val();

            $moduleSelect.empty().append('<option></option>'); // Reset with empty option

            if (selectedCourseId) {
                // Filter modules with matching course
                const filtered = allModuleOptions.filter(function () {
                    return $(this).data('course-id') == selectedCourseId || !$(this).val();
                });
                $moduleSelect.append(filtered);
            } else {
                // If no course selected, show all
                $moduleSelect.append(allModuleOptions);
            }

            $moduleSelect.val(null).trigger('change'); // Reset selected value
        });
    }

    return {
        init: function () {
            initDataTable();
            searchForm();
            openCreateModal();
            filterModules();
        },
    };
})();