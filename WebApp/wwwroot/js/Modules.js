var modules = function () {
    const controller = 'Course';
    var dt;
    const courseId = parseInt($('[name="Id"]').val()) || 0;

    var initDataTable = function () {
        //if (!courseId) return;

        dt = $('#Modules').DataTable({
            processing: true,
            serverSide: true,
            autoWidth: false,
            ajax: {
                url: `/Admin/${controller}/GetAllModules`,
                type: "POST",
                datatype: "json",
                data: function (d) {
                    d.courseId = courseId;
                    d["search[value]"] = serializeArrayToObject("ModulesSearchForm");
                }
            },
            order: [[3, 'asc']],
            columns: [
                {
                    width: "5%",
                    render: function (data, type, row, meta) {
                        return meta.settings._iDisplayStart + meta.row + 1;
                    },
                    orderable: false
                },
                { data: "moduleTitle", name: "ModuleTitle", autowidth: true },
                { data: "moduleOrder", name: "ModuleOrder", autowidth: true },
                {
                    data: "isActive", name: "isActive", width: "10%",
                    render: function (data, type, row) {
                        if (row.isActive) {
                            return `<span class="badge badge-light-success fs-6">${Messages.Active}</span>`;
                        } else {
                            return `<span class="badge badge-light-danger fs-6">${Messages.Inactive}</span>`;
                        }
                    }
                },
                { data: "actions", orderable: false, searchable: false, width: "6%" }
            ],
            rowCallback: function (row, data, index) {
                $(row).on('dblclick', function () {
                    getModal("EditModuleModal", data.id, "edit");
                });
            },
            language: Language
        });

        dt.on('draw', function () {
            KTMenu.createInstances(); // init KTMenu
            deleteElement();
            openEditModal();
            toggleActivation();
        });
    };

    // search function
    var searchForm = function () {
        search("#searchInput", "#clearSearchBtn", ".btnSearchModule", function () {
            dt.destroy();
            initDataTable();
        });
    };

    var openCreateModal = function () {
        $(".openModuleModal").off("click").on("click", function () {
            const courseId = getCourseIdFromUrl();
            if (!courseId || courseId <= 0) {
                toastr.warning(Messages.AlertMessage, Messages.PleaseSelectCourseFirst);
                return;
            }
            getModal("CreateModuleModal", courseId, "create");
        });
    };

    const getCourseIdFromUrl = function () {
        const urlParts = window.location.pathname.split('/');
        const courseId = parseInt(urlParts[urlParts.length - 1]);
        return isNaN(courseId) ? 0 : courseId;
    };

    // فتح مودال التعديل الوحدة
    var openEditModal = function () {
        $(".btnModuleEdit").off("click").on("click", function () {
            const elementId = $(this).attr("element-id");
            getModal("EditModuleModal", elementId, "edit");
        });
    };

    // تحميل المودال وعرضه
    var getModal = function (action, elementId, mode) {

        $.ajax({
            url: `/Admin/${controller}/${action}/${elementId}/`,
            type: 'GET',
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
                $('#modal').on('shown.bs.modal', function () {
                    $('input[type="text"]:first', this).focus();
                });

                submitForm(mode);
            },
            error: function () {
                toastr.error(Messages.AlertMessage, Messages.OperationFailed);
            }
        });
    };


    var submitForm = function (mode) {
        $("#formModule").on("submit", function (e) {
            e.preventDefault();
            const form = $(this);
            const data = form.serialize();
            let url = mode === "edit"
                ? `/Admin/${controller}/EditModule`
                : `/Admin/${controller}/CreateModule`;

            saveOrUpdate(url, data, form)
                .then(function (result) {
                    $('#modal').modal('hide');
                    dt.ajax.reload(null, false);
                })
                .catch(function () {
                    return;
                });
        });
    };

    var deleteElement = function () {
        $(".btnModuleDelete").off("click").click(function () {
            const elementId = $(this).attr("element-id");

            deleteFunction(`/Admin/${controller}/DeleteModule/${elementId}`)
                .then(function (result) {
                    if (result && result.success) {
                        dt.ajax.reload(null, false);
                    }
                });
        });
    };

    // Toggle Activation
    var toggleActivation = function () {
        $(".btnToggleActivation").off("click").on("click", function () {
            const id = $(this).attr("element-id");
            postData(`/Admin/${controller}/ToggleActivationModule/${id}`, function () {
                dt.ajax.reload(null, false);
            });
        });
    }

    return {
        init: function () {
            initDataTable();
            searchForm();
            openCreateModal();
        }
    }
}();
