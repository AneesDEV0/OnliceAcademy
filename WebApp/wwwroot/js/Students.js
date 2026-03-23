var students = function () {
    const controller = 'Student';
    var dt;

    var initDataTable = function () {
        dt = $('#Students').DataTable({
            processing: true,
            serverSide: true,
            autoWidth: false,
            ajax: {
                url: `/Admin/${controller}/GetAll`,
                type: "POST",
                datatype: "json",
                data: { "search[value]": serializeArrayToObject("SearchForm") }
            },
            order: [[2, 'asc']],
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
                {
                    width: "7%",
                    render: function (data, type, row) {
                        var imgPath = "assets/media/avatars/3d_Male.jpg";

                        if (!row.gender || row.gender.toLowerCase() === "male") {
                            imgPath = "assets/media/avatars/3d_Male.jpg";
                        } else if (row.gender.toLowerCase() === "female") {
                            imgPath = "assets/media/avatars/3d_Female.jpg";
                        }

                        if (row.profilePhotoPath && row.profilePhotoPath !== "") {
                            imgPath = row.profilePhotoPath;
                        }

                        return `<img class="image-input image-input-circle" width="40" src="${imgPath}" />`;
                    },
                    orderable: false
                },
                { data: "fullName", name: "ApplicationUser.FullName", autowidth: true },
                { data: "phoneNumber", name: "ApplicationUser.PhoneNumber", autowidth: true },
                {
                    data: "phoneNumberConfirmed", name: "ApplicationUser.PhoneNumberConfirmed", autowidth: true,
                    render: function (data, type, row) {
                        if (data) {
                            return `<span class="badge badge-light-success fs-6">${Messages.Confirmed}</span>`;
                        } else {
                            return `<span class="badge badge-light-warning fs-6">${Messages.NotConfirmed}</span>`;
                        }
                    }
                },
                { data: "schoolName", name: "SchoolName", autowidth: true },
                {
                    data: null,
                    name: "City.Country.Name",
                    render: function (data, type, row) {
                        return row.city && row.city.country && row.city.country.name ? row.city.country.name : "";
                    },
                    autowidth: true
                },
                {
                    data: null,
                    name: "City.Name",
                    render: function (data, type, row) {
                        return row.city && row.city.name ? row.city.name : "";
                    },
                    autowidth: true
                },
                {
                    data: "gender", name: "ApplicationUser.Gender", autoWidth: true,
                    render: function (data, type, row) {
                        if (data === "Male") return Messages.Male;
                        if (data === "Female") return Messages.Female;
                        return "";
                    }
                },
                {
                    data: "isActive", name: "ApplicationUser.IsActive", autowidth: true,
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
                    openDetailsPage(data.id);
                });
            },
            language: Language
        });

        dt.on('draw', function () {
            KTMenu.createInstances(); // init KTMenu

            deleteElement();
            toggleActivation();
            toggleConfirmation();
            bindDetailsButtons();
        });
    }

    // search funcation
    var searchForm = function () {
        search("#searchInput", "#clearSearchBtn", ".btnSearch", function () {
            dt.destroy();
            initDataTable();
        });
    };

    // delete function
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

    // Toggle Activation
    var toggleActivation = function () {
        $(".btnToggleActivation").off("click").on("click", function () {
            const id = $(this).attr("element-id");
            postData(`/Admin/${controller}/ToggleActivation/${id}`, function () {
                dt.ajax.reload(null, false);
            });
        });
    }

    // Toggle Confirmation
    var toggleConfirmation = function () {
        $(".btnToggleConfirmation").off("click").on("click", function () {
            const id = $(this).attr("element-id");
            postData(`/Admin/${controller}/TogglePhoneConfirmation/${id}`, function () {
                dt.ajax.reload(null, false);
            });
        });
    }

    // Filter cities by selected country
    var filterCities = function () {
        const $countrySelect = $('select[name="CountryId"]');
        const $citySelect = $('select[name="CityId"]');

        const allCityOptions = $citySelect.find('option').clone(); // Backup original list

        $countrySelect.on('change', function () {
            const selectedCountryId = $(this).val();

            $citySelect.empty().append('<option></option>'); // Reset with empty option

            if (selectedCountryId) {
                // Filter cities with matching country
                const filtered = allCityOptions.filter(function () {
                    return $(this).data('country-id') == selectedCountryId || !$(this).val();
                });
                $citySelect.append(filtered);
            } else {
                // If no country selected, show all
                $citySelect.append(allCityOptions);
            }

            $citySelect.val(null).trigger('change'); // Reset selected value
        });
    }

    return {
        init: function () {
            initDataTable();
            searchForm();
            filterCities();
        }
    }
}();