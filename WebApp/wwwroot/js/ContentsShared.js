// ContentsShared.js - Common functionality for Contents and ContentsCourse
var ContentsShared = (function () {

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
                { data: "title", name: "Title", autowidth: true },
                {
                    data: "contentType",
                    name: "contentType",
                    autoWidth: true,
                    render: function (data, type, row) {
                        return renderContentType(data);
                    },
                },
                { data: "module.title", name: "module.title", autowidth: true },
                // Note: Contents.js has "course.name" column, ContentsCourse.js doesn't
                {
                    data: "contentUrl",
                    name: "ContentUrl",
                    autowidth: true,
                    render: function (data, type, row) {
                        return data
                            ? `<a href="${data}" target="_blank" class="text-primary opacity-75-hover fw-bolder">${Messages.VisitLink}</a>`
                            : ``;
                    },
                },
                {
                    data: "isFree", name: "isFree", width: "10%",
                    render: function (data, type, row) {
                        if (row.isFree) {
                            return `<span class="badge badge-light-success fs-6">${Messages.Free}</span>`;
                        } else {
                            return `<span class="badge badge-light-warning fs-6">${Messages.SubscriptionRequired}</span>`;
                        }
                    }
                },
                { data: "actions", orderable: false, searchable: false, width: "6%" },
            ],
            language: Language,
        };
    };

    // Common content type rendering
    var renderContentType = function (data) {
        if (data === "Lecture") {
            return `<div class="d-flex align-items-center gap-2">
                        <span class="svg-icon svg-icon-2 text-gray-600">
                            <svg xmlns="http://www.w3.org/2000/svg" width="24" height="24" viewBox="0 0 24 24" fill="none">
                                <path d="M21 6.30005C20.5 5.30005 19.9 5.19998 18.7 5.09998C17.5 4.99998 14.5 5 11.9 5C9.29999 5 6.29998 4.99998 5.09998 5.09998C3.89998 5.19998 3.29999 5.30005 2.79999 6.30005C2.19999 7.30005 2 8.90002 2 11.9C2 14.8 2.29999 16.5 2.79999 17.5C3.29999 18.5 3.89998 18.6001 5.09998 18.7001C6.29998 18.8001 9.29999 18.8 11.9 18.8C14.5 18.8 17.5 18.8001 18.7 18.7001C19.9 18.6001 20.5 18.4 21 17.5C21.6 16.5 21.8 14.9 21.8 11.9C21.8 9.00002 21.5 7.30005 21 6.30005ZM9.89999 15.7001V8.20007L14.5 11C15.3 11.5 15.3 12.5 14.5 13L9.89999 15.7001Z" fill="currentColor"/>
                            </svg>
                        </span>
                        <span class="fw-semibold">${Messages.Lesson}</span>
                    </div>`;
        } else if (data === "Exam") {
            return `<div class="d-flex align-items-center gap-2">
                        <span class="svg-icon svg-icon-2 text-gray-600">
                            <svg xmlns="http://www.w3.org/2000/svg" width="24" height="24" viewBox="0 0 24 24" fill="none">
                                <path opacity="0.3" d="M19 22H5C4.4 22 4 21.6 4 21V3C4 2.4 4.4 2 5 2H14L20 8V21C20 21.6 19.6 22 19 22ZM12.5 18C12.5 17.4 12.6 17.5 12 17.5H8.5C7.9 17.5 8 17.4 8 18C8 18.6 7.9 18.5 8.5 18.5L12 18C12.6 18 12.5 18.6 12.5 18ZM16.5 13C16.5 12.4 16.6 12.5 16 12.5H8.5C7.9 12.5 8 12.4 8 13C8 13.6 7.9 13.5 8.5 13.5H15.5C16.1 13.5 16.5 13.6 16.5 13ZM12.5 8C12.5 7.4 12.6 7.5 12 7.5H8C7.4 7.5 7.5 7.4 7.5 8C7.5 8.6 7.4 8.5 8 8.5H12C12.6 8.5 12.5 8.6 12.5 8Z" fill="currentColor"/>
                                <rect x="7" y="17" width="6" height="2" rx="1" fill="currentColor"/>
                                <rect x="7" y="12" width="10" height="2" rx="1" fill="currentColor"/>
                                <rect x="7" y="7" width="6" height="2" rx="1" fill="currentColor"/>
                                <path d="M15 8H20L14 2V7C14 7.6 14.4 8 15 8Z" fill="currentColor"/>
                            </svg>
                        </span>
                        <span class="fw-semibold">${Messages.Exam}</span>
                    </div>`;
        }
        return "";
    };

    // Common search functionality
    var initSearchForm = function (searchSelector, clearSelector, buttonSelector, callback) {
        search(searchSelector, clearSelector, buttonSelector, callback);
    };

    // Common delete functionality
    var bindDeleteElement = function (dt, controller) {
        $(".btnDelete")
            .off("click")
            .on("click", function () {
                const elementId = $(this).attr("element-id");
                deleteFunction(`/Admin/${controller}/Delete/${elementId}`)
                    .then(function (result) {
                        if (result && result.success) {
                            dt.ajax.reload(null, false);
                        }
                    });
            });
    };

    // Common edit modal functionality
    var bindEditModal = function (getModalCallback) {
        $(".btnEdit")
            .off("click")
            .on("click", function () {
                const elementId = $(this).attr("element-id");
                getModalCallback("EditModal", elementId, "edit");
            });
    };

    // Common modal setup and configuration
    var setupModal = function (result, getModalCallback) {
        $("#modal-xl .modal-content").html(result);

        // Rebind event handler before showing the modal
        $("#modal-xl")
            .off("shown.bs.modal")
            .on("shown.bs.modal", function () {
                $('input[type="text"]:first', this).focus();

                const initialUrl = $("#ContentUrl").val();
                if (initialUrl) {
                    updateYouTubePreview(initialUrl);
                }

                $("#ContentUrl").on("input paste change", function () {
                    updateYouTubePreview($(this).val());
                });
            });

        $("#modal-xl").modal("show");

        let allowClose = false;

        $("#modal-xl")
            .off("hide.bs.modal")
            .on("hide.bs.modal", function (e) {
                if (!allowClose) {
                    e.preventDefault();
                    Swal.fire({
                        title: Messages.CloseConfirmTitle,
                        text: Messages.CloseConfirmMessage,
                        icon: "warning",
                        showCancelButton: true,
                        confirmButtonText: Messages.ConfirmCloseButton,
                        cancelButtonText: Messages.CancelCloseButton,
                        reverseButtons: true,
                        customClass: {
                            confirmButton: "btn btn-warning",
                            cancelButton: "btn btn-light",
                        },
                        buttonsStyling: false,
                    }).then((result) => {
                        if (result.isConfirmed) {
                            // stop iframe
                            const iframe = document.getElementById('youtubeIframe');
                            if (iframe) {
                                iframe.src = iframe.src;
                            }

                            allowClose = true;
                            $("#modal-xl").modal("hide");
                        }
                    });
                }
            });

        $("#modal-xl")
            .find('[data-control="select2"]')
            .select2({
                minimumResultsForSearch: Infinity,
                dropdownParent: $("#modal-xl"),
            });
    };

    // Common form submission
    var bindSubmitForm = function (dt, controller, mode) {
        $("#form").on("submit", function (e) {
            e.preventDefault();
            const form = $(this);
            const data = form.serialize();

            let url = mode === "edit" ? `/Admin/${controller}/Edit/` : `/Admin/${controller}/Create/`;

            saveOrUpdate(url, data, form)
                .then(function (result) {
                    if (mode === "create") {
                        clearContentFieldsOnly();
                    }
                    dt.ajax.reload(null, false);
                })
                .catch(function () {
                    return;
                });
        });
    };

    // Common field clearing after create
    var clearContentFieldsOnly = function () {
        $('input[name="Title"]').val("");
        $("#ContentType").val("").trigger("change");
        $("#IsFree").prop("checked", false);
        $("#ContentUrl").val("");
        $("#youtubeIframe").attr("src", "");
        $("#linkVideoPreview").hide();
        $("#videoFile").val("");
        $("#videoPreview").attr("src", "").hide();
        $("#videoPreviewContainer").hide();
        $("#videoLoading").hide();
        $("#uploadResult").text("");
        $("#uploadButton").prop("disabled", true);
        $("#FileSelect").val("");
        $("#FilePath").val("");
        $("#examPdfPreview").hide();
        $("#examPdfFileLink").hide().attr("href", "#");
        $("#examPdfFileName").hide().text("");
        $("#urlField, #videoSection, #examFields").hide();
    };

    // Common content type field binding
    var bindContentTypeFields = function () {
        const handleChange = function () {
            const selected = $("#ContentType").val();
            $("#videoSection").hide();
            $("#examFields").hide();

            if (selected === "1") {
                $("label[for='ContentUrl']").addClass("required");
                $("#urlField").show();
                $("#videoSection").show();
            } else if (selected === "2") {
                $("label[for='ContentUrl']").removeClass("required");
                $("#urlField").show();
                $("#examFields").show();
            }
        };

        $("#ContentType").on("change", handleChange);
        handleChange();
    };

    // Common YouTube preview functionality
    var updateYouTubePreview = function (url) {
        const previewContainer = $("#linkVideoPreview");
        const iframe = $("#youtubeIframe");

        const youtubeRegex = /(?:https?:\/\/)?(?:www\.)?(?:youtube\.com\/watch\?v=|youtu\.be\/)([a-zA-Z0-9_-]{11})/;
        const match = url.match(youtubeRegex);

        if (match && match[1]) {
            const videoId = match[1];
            iframe.attr("src", `https://www.youtube.com/embed/${videoId}?hl=ar&rel=0`);
            previewContainer.show();
        } else {
            iframe.attr("src", "");
            previewContainer.hide();
        }
    };

    // Common modal inputs initialization
    var initModalInputs = function () {
        // File upload for PDF exams
        $("#FileSelect").on("change", function () {
            const file = this.files[0];
            const preview = $("#examPdfPreview");
            const label = $("#examPdfFileName");
            const link = $("#examPdfFileLink");
            const filePathInput = document.querySelector('[name="FilePath"]');
            const fileUploadingSpinner = document.getElementById("fileUploadingSpinner");

            if (file && file.type === "application/pdf") {
                link.hide();
                label.text(file.name).show();
                preview.show();
                $(".btnSubmit").prop("disabled", true);
                fileUploadingSpinner.style.display = "block";

                const formData = new FormData();
                formData.append("File", file);
                formData.append("target", "LectureFiles");
                formData.append("oldFilePath", filePathInput.value);

                $.ajax({
                    url: "/Admin/MvcFiles/UploadFile",
                    type: "POST",
                    data: formData,
                    processData: false,
                    contentType: false,
                    success: function (res) {
                        if (res.success === true) {
                            filePathInput.value = res.relativePath;
                            toastr.success(Messages.AlertMessage, Messages.FileUploadSuccess);
                        } else {
                            toastr.error(Messages.AlertMessage, Messages.FileUploadFailed);
                        }
                    },
                    error: function (e) {
                        toastr.error(Messages.AlertMessage, Messages.FileUploadFailed);
                    },
                    complete: function () {
                        $(".btnSubmit").prop("disabled", false);
                        fileUploadingSpinner.style.display = "none";
                    },
                });
            } else {
                if (link.attr("href") && link.attr("href") !== "#") {
                    link.show();
                } else {
                    link.hide();
                }
                label.hide().text("");
                preview.toggle(link.is(":visible"));
            }
        });

        // Video file preview
        $("#videoFile").on("change", function () {
            const fileSelected = this.files && this.files.length > 0;
            $("#uploadButton").prop("disabled", !fileSelected);

            const videoLinkNote = document.getElementById("videoLinkNote");

            videoLinkNote.style.display = fileSelected ? "block" : "none";

            const spinner = document.getElementById("videoLoading");
            const resultBox = document.getElementById("uploadResult");
            const videoPreview = document.getElementById("videoPreview");
            const previewContainer = document.getElementById("videoPreviewContainer");
            const file = this.files[0];

            if (file) {
                const reader = new FileReader();
                spinner.style.display = "block";
                previewContainer.style.display = "none";
                resultBox.textContent = "";

                reader.onload = function (e) {
                    videoPreview.src = e.target.result;
                    spinner.style.display = "none";
                    previewContainer.style.display = "block";
                };

                reader.onerror = function () {
                    spinner.style.display = "none";
                    toastr.warning("حدث خطأ ما", "فشل في معاينة الفيديو.");
                };

                reader.readAsDataURL(file);
            }
        });

        // Video upload to YouTube
        $("#uploadButton").on("click", function () {
            const fileInput = document.getElementById("videoFile");
            const spinner = document.getElementById("videoLoading");
            const resultBox = document.getElementById("uploadResult");
            const file = fileInput.files[0];
            const title = document.querySelector('[name="Title"]').value;

            const description = "دروس أكاديمية اقرأ";
            const contentUrlInput = document.querySelector('[name="ContentUrl"]');

            if (!file) {
                toastr.warning("خطأ في الإدخال", "الرجاء اختيار ملف فيديو.");
                return;
            }

            const maxSizeBytes = 4 * 1024 * 1024 * 1024; // 4 GB
            if (file.size > maxSizeBytes) {
                toastr.error("حجم الملف كبير جدًا", "الحد الأقصى هو 4 جيجابايت.");
                return;
            }

            if (!title || title.trim() === "") {
                toastr.warning("خطأ في الإدخال", "الرجاء إدخال عنوان الدرس.");
                return;
            }

            $("#uploadButton").prop("disabled", true);
            const formData = new FormData();
            formData.append("videoFile", file);
            formData.append("title", title);
            formData.append("description", description);
            spinner.style.display = "block";
            resultBox.textContent = "";

            $.ajax({
                url: "/Admin/UploadVideos/UploadForm",
                type: "POST",
                data: formData,
                processData: false,
                contentType: false,
                success: function (result) {
                    const youtubeLink = `https://www.youtube.com/watch?v=${result.videoId}`;
                    contentUrlInput.value = youtubeLink;
                    $("#ContentUrl").prop("readonly", true);
                    resultBox.classList.remove("text-danger");
                    resultBox.classList.add("text-success");
                    resultBox.textContent = result.message;

                    $("#uploadButton").prop("disabled", true);
                },
                error: function (e) {
                    const errText = e.responseText;
                    resultBox.classList.remove("text-success");
                    resultBox.classList.add("text-danger");
                    resultBox.textContent = "فشل الرفع: " + errText;

                    $("#uploadButton").prop("disabled", false);
                },
                complete: function () {
                    spinner.style.display = "none";
                },
            });
        });
    };

    // Public API
    return {
        getDataTableConfig: getDataTableConfig,
        initSearchForm: initSearchForm,
        bindDeleteElement: bindDeleteElement,
        bindEditModal: bindEditModal,
        setupModal: setupModal,
        bindSubmitForm: bindSubmitForm,
        clearContentFieldsOnly: clearContentFieldsOnly,
        bindContentTypeFields: bindContentTypeFields,
        updateYouTubePreview: updateYouTubePreview,
        initModalInputs: initModalInputs,
        renderContentType: renderContentType
    };
})();