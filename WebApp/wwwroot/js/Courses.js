var courses = function () {
    const controller = 'Course';
    var dt;

    var initDataTable = function () {
        dt = $('#Courses').DataTable({
            processing: true,
            serverSide: true,
            autoWidth: false,
            ajax: {
                url: `/Admin/${controller}/GetAll`,
                type: "POST",
                datatype: "json",
                data: { "search[value]": serializeArrayToObject("SearchForm") }
            },
            order: [[1, 'asc']],
            columnDefs: [{
                targets: [0],
                visible: true,
                searchable: false
            }],
            columns: [
                {
                    width: "5%",
                    render: function (data, type, row, meta) {
                        return meta.settings._iDisplayStart + meta.row + 1;
                    },
                    orderable: false
                },
                { data: "name", name: "Name", autowidth: true },
                { data: "teacherName", name: "TeacherName", autowidth: true },
                { data: "price", name: "Price", autowidth: true },
                { data: "category.name", name: "category.name", autowidth: true },
                {
                    data: "whatsAppLink", name: "WhatsAppLink", autowidth: true,
                    render: function (data, type, row) {
                        return data
                            ? `<a href="${data}" target="_blank" class="text-primary opacity-75-hover fw-bolder">${Messages.VisitLink}</a>`
                            : ``;
                    }
                },
                { data: "actions", orderable: false, searchable: false, width: "6%" }
            ],
            rowCallback: function (row, data, index) {
                $(row).on('dblclick', function () {
                    openDetailsPage(data.id);
                });
            },
            language: Language
        });

        dt.on('draw', function () {
            KTMenu.createInstances(); // init KTMenu

            deleteElement();
            bindEditButtons();
            bindDetailsButtons();
        });
    };

    var searchForm = function () {
        search("#searchInput", "#clearSearchBtn", ".btnSearch", function () {
            dt.destroy();
            initDataTable();
        });
    };

    var bindEditButtons = function () {
        $(".btnEdit").off("click").on("click", function () {
            const elementId = $(this).attr("element-id");
            openEditPage(elementId);
        });
    }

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

    // Edit Page
    var openEditPage = function (elementId) {
        if (!elementId) return;
        window.open(`/Admin/${controller}/Edit/${elementId}`, '_self');
    }

    // Submit Create Edit Form Function
    var submitCourseForm = function () {
        $("#createEditForm").on("submit", function (e) {
            e.preventDefault();

            const form = $(this);
            const courseId = parseInt(form.find('[name="Id"]').val()) || 0;
            const isNew = courseId === 0;
            const url = isNew ? `/Admin/Course/Create/` : `/Admin/Course/Edit/${courseId}`;
            const data = form.serialize();

            saveOrUpdate(url, data, form)
                .then(function (result) {
                    if (isNew) {
                        // بعد الإضافة، انتقل إلى صفحة التعديل
                        setTimeout(function () {
                            window.location.href = `/Admin/${controller}/Edit/${result.returnId}`;
                        }, 500);
                    } else {
                        const newName = form.find('[name="Name"]').val();
                        $(".span-title").text(`${Messages.EditCourse} : ${newName}`);
                    }
                })
                .catch(function () {
                    return;
                });
        });
    }

    // Delete Function
    var deleteElement = function () {
        $(".btnDelete").off("click").click(function () {
            const elementId = $(this).attr("element-id");

            deleteFunction(`/Admin/${controller}/Delete/${elementId}`)
                .then(function (result) {
                    if (result && result.success) {
                        dt.ajax.reload(null, false);
                    }
                });
        });
    };

    const initImageUploader = (fileInputId, hiddenFieldSelector, previewSelector, targetFolder) => {
        uploadImage({
            fileInputId,
            target: targetFolder,
            hiddenFieldSelector,
            imagePreviewSelector: previewSelector,
        });
    };

    return {
        init: function () {
            initDataTable();
            searchForm();
            submitCourseForm();

            //upload Course Image
            initImageUploader('CoursePhotoInput', '#CoursePhotoPath', '#imgCoursePreview', 'CourseImages');
            //upload Teacher Image
            initImageUploader('TeacherPhotoInput', '#TeacherPhotoPath', '#imgTeacherPreview', 'TeacherImages');
        }
    };
}();
