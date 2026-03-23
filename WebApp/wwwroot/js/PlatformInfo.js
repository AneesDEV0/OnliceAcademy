var platformInfo = function () {

    var controller = "PlatformInfo";

    var openUpdateModal = function () {
        $(".openModal").off("click").on("click", function () {
            const section = $(this).data("section");
            getModal("ShowUpdateInfoModal", section);
        });
    };

    var getModal = function (action, section) {
        $.ajax({
            url: `/Admin/${controller}/${action}?section=${section}`,
            type: 'GET',
            success: function (result, status, xhr) {
                var contentType = xhr.getResponseHeader("content-type") || "";

                if (contentType.indexOf("application/json") > -1) {

                    if (!result.success) {
                        toastr.error(result.message);
                    }
                    return;
                }

                $('#modal-lg .modal-content').html(result);
                $('#modal-lg').modal('show');
                $('#modal-lg').on('shown.bs.modal', function () {
                    tinymce.remove(); // Clean up any existing editors (important if modal reopens)

                    tinymce.init({
                        selector: '#Content',
                        height: 200,
                        //   menubar: false,
                        plugins: [
                            'advlist', 'autolink', 'lists', 'link', 'preview', 'image', 'charmap',
                            'anchor', 'searchreplace', 'visualblocks', 'code', 'fullscreen',
                            'insertdatetime', 'media', 'table', 'help', 'wordcount'
                        ],
                        toolbar: 'undo redo | blocks fontfamily fontsize | bold italic underline strikethrough | ' +
                            'link image media table mergetags | addcomment showcomments | ' +
                            'spellcheckdialog a11ycheck typography | align lineheight | ' +
                            'checklist numlist bullist indent outdent | emoticons charmap | removeformat',
                        tinycomments_mode: 'embedded',
                        tinycomments_author: 'Academy',
                        skin: 'oxide', // You can change to 'oxide-dark' for dark theme
                        content_css: 'default',
                        directionality: 'rtl',
                        language: 'ar',
                        language_url: '/assets/plugins/custom/tinymce/langs/ar.js',
                        setup: function (editor) {
                            editor.on('init', function () {
                                // Custom initialization if needed
                                console.log('TinyMCE initialized successfully');
                            });
                        }
                    });

                    $('input[type="textarea"]:first', this).focus();
                });

                submitForm();
            },
            error: function () {
                toastr.error(Messages.AlertMessage, Messages.OperationFailed);
            }
        });
    };

    // When the modal is hidden
    $('#modal-lg').on('hidden.bs.modal', function () {
        tinymce.remove(); // Remove editor instance to clean up
    });

    var submitForm = function () {
        const form = $("#form");
        form.off("submit").on("submit", function (e) {
            e.preventDefault();

            // Push TinyMCE content into the textarea
            if (typeof tinymce !== 'undefined') {
                tinymce.triggerSave();
            }

            const data = form.serialize();
            const url = `/Admin/${controller}/Edit`;

            saveOrUpdate(url, data, form)
                .then(function () {
                    $('#modal-lg').modal('hide');

                    location.reload();
                })
                .catch(function () {
                    // do nothing
                });
        });
    };

    var submitEditWhatsAppSupportForm = function () {
        const form = $("#editWhatsAppSupportForm");
        const input = $("#whatsAppInput");
        const submitButton = $("#editWhatsAppSupportButton");

        let originalValue = input.val();

        // Disable button initially
        submitButton.prop("disabled", true);

        // Enable button only if the input value is changed
        input.on("input", function () {
            this.value = this.value.replace(/\D/g, ''); // remove non-digits

            if (input.val().trim() !== originalValue.trim()) {
                submitButton.prop("disabled", false);
            } else {
                submitButton.prop("disabled", true);
            }
        });

        form.off("submit").on("submit", function (e) {
            e.preventDefault();

            // Disable button during submit
            submitButton.prop("disabled", true);

            const data = form.serialize();
            const url = `/Admin/${controller}/EditWhatsAppSupport`;

            saveOrUpdate(url, data, form)
                .then(function () {
                    originalValue = input.val().trim();

                    let newNumber = input.val().trim();

                    const newLink = `https://wa.me/${newNumber}`;

                    const label = $("#whatsAppSupportLabel").text();

                    $("#currentWhatsAppLink").html(`
                        <a href="${newLink}" target="_blank">
                            ${label} ${newLink}
                        </a>
                    `);
                })
                .catch(function () {
                    submitButton.prop("disabled", false)
                });
        });
    };

    var submitEditFacebookLinkForm = function () {
        const form = $("#editFacebookLinkForm");
        const input = $("#FacebookLinkInput");
        const submitButton = $("#editFacebookLinkButton");

        let originalValue = input.val();

        // Disable button initially
        submitButton.prop("disabled", true);

        // Enable button only if the input value is changed
        input.on("input", function () {
            if (input.val().trim() !== originalValue.trim()) {
                submitButton.prop("disabled", false);
            } else {
                submitButton.prop("disabled", true);
            }
        });

        form.off("submit").on("submit", function (e) {
            e.preventDefault();

            // Disable button during submit
            submitButton.prop("disabled", true);

            const data = form.serialize();
            const url = `/Admin/${controller}/EditFacebookLink`;

            saveOrUpdate(url, data, form)
                .then(function () {
                    originalValue = input.val().trim();

                    let newLink = input.val().trim();

                    $("#currentFacebookLink").html(`
                        <a href="${newLink}" target="_blank">
                            ${newLink}
                        </a>
                    `);
                })
                .catch(function () {
                    submitButton.prop("disabled", false)
                });
        });
    };

    var submitEditInstagramLinkForm = function () {
        const form = $("#editInstagramLinkForm");
        const input = $("#InstagramLinkInput");
        const submitButton = $("#editInstagramLinkButton");

        let originalValue = input.val();

        // Disable button initially
        submitButton.prop("disabled", true);

        // Enable button only if the input value is changed
        input.on("input", function () {
            if (input.val().trim() !== originalValue.trim()) {
                submitButton.prop("disabled", false);
            } else {
                submitButton.prop("disabled", true);
            }
        });

        form.off("submit").on("submit", function (e) {
            e.preventDefault();

            // Disable button during submit
            submitButton.prop("disabled", true);

            const data = form.serialize();
            const url = `/Admin/${controller}/EditInstagramLink`;

            saveOrUpdate(url, data, form)
                .then(function () {
                    originalValue = input.val().trim();

                    let newLink = input.val().trim();

                    $("#currentInstagramLink").html(`
                        <a href="${newLink}" target="_blank">
                            ${newLink}
                        </a>
                    `);
                })
                .catch(function () {
                    submitButton.prop("disabled", false)
                });
        });
    };

    var submitEditTelegramLinkForm = function () {
        const form = $("#editTelegramLinkForm");
        const input = $("#TelegramLinkInput");
        const submitButton = $("#editTelegramLinkButton");

        let originalValue = input.val();

        // Disable button initially
        submitButton.prop("disabled", true);

        // Enable button only if the input value is changed
        input.on("input", function () {
            if (input.val().trim() !== originalValue.trim()) {
                submitButton.prop("disabled", false);
            } else {
                submitButton.prop("disabled", true);
            }
        });

        form.off("submit").on("submit", function (e) {
            e.preventDefault();

            // Disable button during submit
            submitButton.prop("disabled", true);

            const data = form.serialize();
            const url = `/Admin/${controller}/EditTelegramLink`;

            saveOrUpdate(url, data, form)
                .then(function () {
                    originalValue = input.val().trim();

                    let newLink = input.val().trim();

                    $("#currentTelegramLink").html(`
                        <a href="${newLink}" target="_blank">
                            ${newLink}
                        </a>
                    `);
                })
                .catch(function () {
                    submitButton.prop("disabled", false)
                });
        });
    };

    var submitEditYouTubeChannelLinkForm = function () {
        const form = $("#editYouTubeChannelLinkForm");
        const input = $("#YouTubeChannelLinkInput");
        const submitButton = $("#editYouTubeChannelLinkButton");

        let originalValue = input.val();

        // Disable button initially
        submitButton.prop("disabled", true);

        // Enable button only if the input value is changed
        input.on("input", function () {
            if (input.val().trim() !== originalValue.trim()) {
                submitButton.prop("disabled", false);
            } else {
                submitButton.prop("disabled", true);
            }
        });

        form.off("submit").on("submit", function (e) {
            e.preventDefault();

            // Disable button during submit
            submitButton.prop("disabled", true);

            const data = form.serialize();
            const url = `/Admin/${controller}/EditYouTubeChannelLink`;

            saveOrUpdate(url, data, form)
                .then(function () {
                    originalValue = input.val().trim();

                    let newLink = input.val().trim();

                    $("#currentYouTubeChannelLink").html(`
                        <a href="${newLink}" target="_blank">
                            ${newLink}
                        </a>
                    `);
                })
                .catch(function () {
                    submitButton.prop("disabled", false)
                });
        });
    };

    return {
        init: function () {
            openUpdateModal();
            submitEditWhatsAppSupportForm();
            submitEditFacebookLinkForm();
            submitEditInstagramLinkForm();
            submitEditTelegramLinkForm();
            submitEditYouTubeChannelLinkForm();
        }
    }
}();