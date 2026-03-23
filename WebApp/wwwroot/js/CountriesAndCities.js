var countriesAndCities = function () {
    const controller = 'Places';
    var dt;

    var initDataTable = function () {
        dt = $('#CountriesAndCities').DataTable({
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
                {
                    data: "type", name: "Type", autowidth: true,
                    render: function (data) {
                        if (data === "Country") return Messages.Country;
                        if (data === "City") return Messages.City;
                        return "";
                    }
                },
                {
                    data: "countryName", name: "CountryName", autowidth: true,
                    render: function (data) {
                        return data || ``;
                    }
                },
                { data: "actions", orderable: false, searchable: false, width: "6%" }
            ],
            rowCallback: function (row, data, index) {
                $(row).on('dblclick', function () {
                    getModal("EditModal", `${data.id}?type=${data.type}`, "edit");
                });
            },
            language: Language
        });

        dt.on('draw', function () {
            KTMenu.createInstances(); // init KTMenu

            deleteElement();
            openEditModal();
        });
    }

    // search funcation
    var searchForm = function () {
        search("#searchInput", "#clearSearchBtn", ".btnSearch", function () {
            dt.destroy();
            initDataTable();
        });
    };

    // open create model
    var openCreateModal = function () {
        $(".openModal").off("click").on("click", function () {
            getModal("CreateModal", 0, "create");
        });
    };

    // open Edit model
    var openEditModal = function () {
        $(".btnEdit").off("click").on("click", function () {
            const id = $(this).attr("element-id");
            const type = $(this).attr("place-type");
            getModal("EditModal", `${id}?type=${type}`, "edit");
        });
    };

    var getModal = function (action, elementId, mode) {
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
                $('#modal .modal-content').html(result);
                $('#modal').modal('show');
                $('#modal').on('shown.bs.modal', function () {
                    $('input[type="text"]:first', this).focus();
                });

                $("[data-control='select2']").select2({
                    dropdownParent: $("#modal")
                });

                toggleCountryField();
                $('.addressTypeSelect').off("change").on("change", toggleCountryField);

                submitForm(mode);
            },
            error: function () {
                toastr.error(Messages.AlertMessage, Messages.OperationFailed);
            }
        });
    };

    // submit funcation
    var submitForm = function (mode) {
        $("#form").on("submit", function (e) {
            e.preventDefault();
            const form = $(this);
            const data = form.serialize();

            let url = mode === "edit"
                ? `/Admin/${controller}/Edit/`
                : `/Admin/${controller}/Create/`;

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

    // delete function
    var deleteElement = function () {
        $(".btnDelete").off("click").click(function () {
            const id = $(this).attr("element-id");
            const type = $(this).attr("place-type");

            deleteFunction(`/Admin/${controller}/Delete/${id}?type=${type}`)
                .then(function (result) {
                    if (result && result.success) {
                        dt.ajax.reload(null, false);
                    }
                });
        });
    };

    var toggleCountryField = function () {
        const type = $('.addressTypeSelect').val();
        const isNotSelected = type === null;

        if (isNotSelected) {
            $('#countryRow').hide();
            $('#countryRow select').val('');
        } else {
            const isCountry = parseInt(type) === 1; // 1 تعني دولة
            if (isCountry) {
                $('#countryRow').hide();
                $('#countryRow select').val('');

                KTApp.init();
            } else {
                $('#countryRow').show();
                KTApp.init();
            }
        }
    };



    return {
        init: function () {
            initDataTable();
            searchForm();
            openCreateModal();
        }
    }
}();