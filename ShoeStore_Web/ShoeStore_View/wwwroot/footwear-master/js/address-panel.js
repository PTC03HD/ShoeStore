// main.js
$(document).ready(function () {
    /*==========================================
      1. Xử lý Số điện thoại với intlTelInput
    ==========================================*/
    var $phoneInputField = $(".phone-number");
    if ($phoneInputField.length) {
        var phoneInputFieldEl = $phoneInputField.get(0);
        var $countryCodeInput = $(".phone-country-code");
        var phoneInput = window.intlTelInput(phoneInputFieldEl, {
            initialCountry: "auto",
            utilsScript:
                "https://cdnjs.cloudflare.com/ajax/libs/intl-tel-input/17.0.8/js/utils.js"
        });

        // Nếu đã có số điện thoại, set số đó
        if (phoneInputFieldEl.value) {
            phoneInput.setNumber(phoneInputFieldEl.value);
        }

        $("#update-user-info").on("submit", function () {
            var fullPhoneNumber = phoneInput.getNumber();
            if ($countryCodeInput.length) {
                $countryCodeInput.val(fullPhoneNumber);
            }
        });
    }

    // Ẩn các thông báo sau 5 giây
    setTimeout(function () {
        $("#colorlib-contact > div:nth-child(1)").hide();
    }, 5000);

    // Hàm submit form dùng chung (có thể gọi từ HTML)
    window.submitPostForm = function (id, formid, inputId) {
        $("#" + inputId).val(id);
        $("#" + formid).submit();
    };

    /*==========================================
      2. Toggle Hiển thị Mật khẩu
    ==========================================*/
    $(".toggle-password").each(function (index, button) {
        $(button).on("click", function () {
            var $passwordInput = $(".password").eq(index);
            var currentType = $passwordInput.attr("type");
            var newType = currentType === "password" ? "text" : "password";
            $passwordInput.attr("type", newType);

            // Thay đổi hình ảnh biểu thị
            if (newType === "password") {
                $(this)
                    .attr("src", "https://media.geeksforgeeks.org/wp-content/uploads/20210917145551/eye.png")
                    .attr("alt", "Show Password");
            } else {
                $(this)
                    .attr("src", "https://media.geeksforgeeks.org/wp-content/uploads/20210917150049/eyeslash.png")
                    .attr("alt", "Hide Password");
            }
        });
    });

    /*==========================================
      3. Cập nhật Text của Dropdown vào Input Ẩn
    ==========================================*/
    $("#city-province").on("change", function () {
        var provinceText = $(this).find("option:selected").text();
        $("#provinceText").val(provinceText);
    });
    $("#district-town").on("change", function () {
        var districtText = $(this).find("option:selected").text();
        $("#districtText").val(districtText);
    });
    $("#ward-commune").on("change", function () {
        var wardText = $(this).find("option:selected").text();
        $("#wardText").val(wardText);
    });

    /*==========================================
      4. Xử lý Địa chỉ: Tỉnh/Thành - Quận/Huyện - Phường/Xã
           Sử dụng API với Axios
    ==========================================*/
    var apiUrl = "https://vietnam-administrative-division-json-server-swart.vercel.app";
    var apiEndpointDistrict = apiUrl + "/district/?idProvince=";
    var apiEndpointCommune = apiUrl + "/commune/?idDistrict=";

    function getDistrict(idProvince) {
        return axios.get(apiEndpointDistrict + idProvince)
            .then(function (response) {
                return response.data;
            })
            .catch(function (error) {
                console.error("Lỗi lấy danh sách Quận/Huyện:", error);
                return [];
            });
    }

    function getCommune(idDistrict) {
        return axios.get(apiEndpointCommune + idDistrict)
            .then(function (response) {
                return response.data;
            })
            .catch(function (error) {
                console.error("Lỗi lấy danh sách Phường/Xã:", error);
                return [];
            });
    }

    function fetchProvinces(selectSelector) {
        selectSelector = selectSelector || "#city-province";
        return axios.get(apiUrl + "/province")
            .then(function (response) {
                var $provinceSelect = $(selectSelector);
                // Reset lại nội dung trước khi đổ dữ liệu
                $provinceSelect.html("<option value='0' disabled selected>Chọn Tỉnh/Thành...</option>");
                $.each(response.data, function (index, province) {
                    $provinceSelect.append($("<option>", {
                        value: province.idProvince,
                        text: province.name
                    }));
                });
            })
            .catch(function (error) {
                console.error("Lỗi lấy danh sách Tỉnh/Thành:", error);
            });
    }

    // Đổ danh sách Tỉnh/Thành khi tải trang
    fetchProvinces();

    // Khi chọn Tỉnh/Thành, cập nhật dropdown Quận/Huyện và reset dropdown Phường/Xã
    $("#city-province").on("change", function () {
        var idProvince = $(this).val();
        var $districtSelect = $("#district-town");
        var $wardSelect = $("#ward-commune");
        var $districtIndicator = $(".district-town-select > span");

        if ($districtIndicator.length) $districtIndicator.show();

        // Reset dropdown Phường/Xã
        $wardSelect.html("<option value='0' disabled selected>&nbsp;Chọn Phường/Xã...</option>");

        getDistrict(idProvince).then(function (districtList) {
            var outputDistrict = "<option value='0' disabled selected>&nbsp;Chọn Quận/Huyện...</option>";
            $.each(districtList, function (i, district) {
                if (district.idProvince === idProvince) {
                    outputDistrict += "<option value='" + district.idDistrict + "'>&nbsp;" + district.name + "</option>";
                }
            });
            $districtSelect.html(outputDistrict);
            if ($districtIndicator.length) $districtIndicator.hide();
        });
    });

    // Khi chọn Quận/Huyện, cập nhật dropdown Phường/Xã
    $("#district-town").on("change", function () {
        var idDistrict = $(this).val();
        var $wardSelect = $("#ward-commune");
        var $wardIndicator = $(".ward-commune-select > span");

        if ($wardIndicator.length) $wardIndicator.show();

        getCommune(idDistrict).then(function (communeList) {
            var outputCommune = "<option value='0' disabled selected>&nbsp;Chọn Phường/Xã...</option>";
            $.each(communeList, function (i, commune) {
                if (commune.idDistrict === idDistrict) {
                    outputCommune += "<option value='" + commune.idCommune + "'>&nbsp;" + commune.name + "</option>";
                }
            });
            $wardSelect.html(outputCommune);
            if ($wardIndicator.length) $wardIndicator.hide();
        });
    });

    /*==========================================
      5. Popup Chọn Địa chỉ
    ==========================================*/
    var $popup = $("#addressPopup");
    var $overlay = $("#popupOverlay");
    var $popupProvinceSelect = $("#province");

    $("#showPopup").on("click", function () {
        $popup.show();
        $overlay.show();
        // Đổ danh sách Tỉnh/Thành cho popup
        if ($popupProvinceSelect.length) {
            $popupProvinceSelect.html("<option value='0' disabled selected>Chọn Tỉnh/Thành...</option>");
            fetchProvinces("#province");
        }
    });

    function closePopup() {
        $popup.hide();
        $overlay.hide();
    }

    $("#closePopup").on("click", closePopup);
    $overlay.on("click", closePopup);

    /*==========================================
      6. Mapbox: Bản đồ, Geocoder và Reverse Geocoding
    ==========================================*/
    mapboxgl.accessToken =
        "pk.eyJ1IjoicHRjaGQwMyIsImEiOiJjbTZobXFrcnMwM292MnFxMHg2NzVhOWlhIn0.IHs4mXuTPnAdKeZa4jRTtA";
    var map = new mapboxgl.Map({
        container: "map",
        style: "mapbox://styles/mapbox/streets-v12",
        center: [106.6297, 10.8231],
        zoom: 12
    });

    // Khởi tạo MapboxGeocoder và thêm vào phần tử chứa input tìm kiếm
    var geocoder = new MapboxGeocoder({
        accessToken: mapboxgl.accessToken,
        mapboxgl: mapboxgl,
        marker: false,
        proximity: [106.6297, 10.8231]
    });
    geocoder.addTo("#searchLocation");

    // Sau 500ms tùy chỉnh style cho input của geocoder
    setTimeout(function () {
        var $geocoderInput = $(".mapboxgl-ctrl-geocoder input");
        if ($geocoderInput.length) {
            $geocoderInput.addClass("form-control")
                .css({
                    "font-family": "'Montserrat', Arial, sans-serif",
                    "border": "1px solid #ccc",
                    "padding": "8px"
                });
        }
        $(".mapboxgl-ctrl-geocoder--icon").hide();
    }, 500);

    // Hàm cập nhật marker và input địa chỉ
    var marker = new mapboxgl.Marker();
    function updateMarkerAndAddress(coordinates, address) {
        marker.setLngLat(coordinates).addTo(map);
        var $geocoderInput = $(".mapboxgl-ctrl-geocoder input");
        if ($geocoderInput.length) {
            $geocoderInput.val(address);
        }
        $("#selectedAddress").val(address);
        map.flyTo({ center: coordinates, zoom: 14 });
    }

    // Khi geocoder trả về kết quả
    geocoder.on("result", function (e) {
        var coordinates = e.result.geometry.coordinates;
        updateMarkerAndAddress(coordinates, e.result.place_name);
    });

    // Khi người dùng click trên bản đồ: gọi Reverse Geocoding
    map.on("click", function (e) {
        var lngLat = e.lngLat;
        $.getJSON(
            "https://api.mapbox.com/geocoding/v5/mapbox.places/" +
            lngLat.lng +
            "," +
            lngLat.lat +
            ".json?access_token=" +
            mapboxgl.accessToken,
            function (data) {
                if (data.features && data.features.length > 0) {
                    var address = data.features[0].place_name;
                    updateMarkerAndAddress([lngLat.lng, lngLat.lat], address);
                } else {
                    alert("Không tìm thấy địa chỉ!");
                }
            }
        ).fail(function (jqXHR, textStatus, errorThrown) {
            console.error("Lỗi khi lấy địa chỉ:", textStatus);
        });
    });

    // Tìm kiếm địa chỉ dựa trên thông tin Tỉnh, Quận, Phường
    function searchAddress() {
        var province = $.trim($("#provinceText").val() || "");
        var district = $.trim($("#districtText").val() || "");
        var ward = $.trim($("#wardText").val() || "");
        if (province && district && ward) {
            var fullAddress = ward + ", " + district + ", " + province + ", Vietnam";
            $.getJSON(
                "https://api.mapbox.com/geocoding/v5/mapbox.places/" +
                encodeURIComponent(fullAddress) +
                ".json?access_token=" +
                mapboxgl.accessToken +
                "&country=VN&limit=1",
                function (data) {
                    if (data.features && data.features.length > 0) {
                        var coordinates = data.features[0].geometry.coordinates;
                        updateMarkerAndAddress(coordinates, data.features[0].place_name);
                    } else {
                        alert("Không tìm thấy địa điểm. Hãy kiểm tra lại thông tin!");
                    }
                }
            ).fail(function (jqXHR, textStatus, errorThrown) {
                console.error("Lỗi khi tìm kiếm địa chỉ:", textStatus);
            });
        }
    }

    $("#ward-commune").on("change", searchAddress);

    // Kiểm tra các dropdown để bật/tắt tương tác với bản đồ
    function checkInputs() {
        var $mapContainer = $("#map");
        var province = $.trim($("#city-province").val() || "");
        var district = $.trim($("#district-town").val() || "");
        var ward = $.trim($("#ward-commune").val() || "");
        if ($mapContainer.length) {
            if (province !== "0" && district !== "0" && ward !== "0") {
                $mapContainer.css("pointer-events", "auto");
            } else {
                $mapContainer.css("pointer-events", "none");
                $("#searchLocation > div > input").val("");
                map.flyTo({ center: [106.6297, 10.8231], zoom: 12 });
            }
        }
    }
    $("#city-province, #district-town, #ward-commune").on("change", checkInputs);
});

$(document).ready(function () {
    /***********************
     * Các hàm dùng chung (Dropdown địa chỉ, API, Mapbox, …)
     ***********************/

    var apiUrl = "https://vietnam-administrative-division-json-server-swart.vercel.app";
    var apiEndpointDistrict = apiUrl + "/district/?idProvince=";
    var apiEndpointCommune = apiUrl + "/commune/?idDistrict=";

    function getDistrict(idProvince) {
        return axios.get(apiEndpointDistrict + idProvince)
            .then(function (response) {
                return response.data;
            })
            .catch(function (error) {
                console.error("Lỗi lấy danh sách Quận/Huyện:", error);
                return [];
            });
    }

    function getCommune(idDistrict) {
        return axios.get(apiEndpointCommune + idDistrict)
            .then(function (response) {
                return response.data;
            })
            .catch(function (error) {
                console.error("Lỗi lấy danh sách Phường/Xã:", error);
                return [];
            });
    }

    function fetchProvinces(selectSelector) {
        selectSelector = selectSelector || "#city-province";
        return axios.get(apiUrl + "/province")
            .then(function (response) {
                var $provinceSelect = $(selectSelector);
                $provinceSelect.html("<option value='0' disabled selected>Select Province/City...</option>");
                $.each(response.data, function (index, province) {
                    $provinceSelect.append($("<option>", {
                        value: province.idProvince,
                        text: province.name
                    }));
                });
            })
            .catch(function (error) {
                console.error("Lỗi lấy danh sách Tỉnh/Thành:", error);
            });
    }

    /***********************
     * Xử lý cho Popup Create (nếu có)
     ***********************/
    // ... (Mã xử lý popup create đã có)

    /***********************
     * Xử lý cho Popup Update
     ***********************/
    // Khi mở popup update, đổ dữ liệu cho dropdown
    $("#showPopupUpdate").on("click", function () {
        $("#addressPopupUpdate").modal("show");
        // Ẩn phần searchLocation nếu cần
        $("#searchLocationUpdate").attr("hidden", true);
        // Đổ danh sách Tỉnh/Thành cho popup update
        fetchProvinces("#city-province-update");
    });

    // Đóng popup update
    $("#closePopupUpdate, [data-dismiss='modal']").on("click", function () {
        $("#addressPopupUpdate").modal("hide");
    });

    // Xử lý thay đổi dropdown cho popup update
    $("#city-province-update").on("change", function () {
        var idProvince = $(this).val();
        $("#provinceTextUpdate").val($(this).find("option:selected").text());
        $("#district-town-update").html("<option value='0' disabled selected>Select District...</option>");
        $("#ward-commune-update").html("<option value='0' disabled selected>Select Ward/Commune...</option>");

        getDistrict(idProvince).then(function (districtList) {
            var outputDistrict = "<option value='0' disabled selected>Select District...</option>";
            $.each(districtList, function (i, district) {
                if (district.idProvince === idProvince) {
                    outputDistrict += "<option value='" + district.idDistrict + "'>" + district.name + "</option>";
                }
            });
            $("#district-town-update").html(outputDistrict);
        });
    });

    $("#district-town-update").on("change", function () {
        var idDistrict = $(this).val();
        $("#districtTextUpdate").val($(this).find("option:selected").text());
        $("#ward-commune-update").html("<option value='0' disabled selected>Select Ward/Commune...</option>");

        getCommune(idDistrict).then(function (communeList) {
            var outputCommune = "<option value='0' disabled selected>Select Ward/Commune...</option>";
            $.each(communeList, function (i, commune) {
                if (commune.idDistrict === idDistrict) {
                    outputCommune += "<option value='" + commune.idCommune + "'>" + commune.name + "</option>";
                }
            });
            $("#ward-commune-update").html(outputCommune);
        });
    });

    $("#ward-commune-update").on("change", function () {
        $("#wardTextUpdate").val($(this).find("option:selected").text());
        // Tùy chọn: Tự động gọi hàm tìm kiếm địa chỉ nếu cần
        searchAddressUpdate();
    });

    /***********************
     * Xử lý Mapbox cho Popup Update
     ***********************/
    // Khởi tạo Mapbox cho popup update
    mapboxgl.accessToken = "pk.eyJ1IjoicHRjaGQwMyIsImEiOiJjbTZobXFrcnMwM292MnFxMHg2NzVhOWlhIn0.IHs4mXuTPnAdKeZa4jRTtA";
    var mapUpdate = new mapboxgl.Map({
        container: "mapUpdate",
        style: "mapbox://styles/mapbox/streets-v12",
        center: [106.6297, 10.8231],
        zoom: 12
    });

    // Khởi tạo MapboxGeocoder cho popup update
    var geocoderUpdate = new MapboxGeocoder({
        accessToken: mapboxgl.accessToken,
        mapboxgl: mapboxgl,
        marker: false,
        proximity: [106.6297, 10.8231]
    });
    geocoderUpdate.addTo("#searchLocationUpdate");

    // Tùy chỉnh style cho input của geocoder sau 500ms
    setTimeout(function () {
        var $geocoderInputUpdate = $(".mapboxgl-ctrl-geocoder input");
        if ($geocoderInputUpdate.length) {
            $geocoderInputUpdate.addClass("form-control")
                .css({
                    "font-family": "'Montserrat', Arial, sans-serif",
                    "border": "1px solid #ccc",
                    "padding": "8px"
                });
        }
        $(".mapboxgl-ctrl-geocoder--icon").hide();
    }, 500);

    // Hàm cập nhật marker và địa chỉ cho popup update
    var markerUpdate = new mapboxgl.Marker();
    function updateMarkerAndAddressUpdate(coordinates, address) {
        markerUpdate.setLngLat(coordinates).addTo(mapUpdate);
        var $geocoderInputUpdate = $(".mapboxgl-ctrl-geocoder input");
        if ($geocoderInputUpdate.length) {
            $geocoderInputUpdate.val(address);
        }
        $("#selectedAddressUpdate").val(address);
        mapUpdate.flyTo({ center: coordinates, zoom: 14 });
    }

    // Khi người dùng chọn kết quả từ geocoder (popup update)
    geocoderUpdate.on("result", function (e) {
        var coordinates = e.result.geometry.coordinates;
        updateMarkerAndAddressUpdate(coordinates, e.result.place_name);
    });

    // Khi người dùng click trên bản đồ (popup update): sử dụng Reverse Geocoding
    mapUpdate.on("click", function (e) {
        var lngLat = e.lngLat;
        $.getJSON(
            "https://api.mapbox.com/geocoding/v5/mapbox.places/" +
            lngLat.lng +
            "," +
            lngLat.lat +
            ".json?access_token=" +
            mapboxgl.accessToken,
            function (data) {
                if (data.features && data.features.length > 0) {
                    var address = data.features[0].place_name;
                    updateMarkerAndAddressUpdate([lngLat.lng, lngLat.lat], address);
                } else {
                    alert("Không tìm thấy địa chỉ!");
                }
            }
        ).fail(function (jqXHR, textStatus, errorThrown) {
            console.error("Lỗi khi lấy địa chỉ:", textStatus);
        });
    });

    // Hàm tìm kiếm địa chỉ dựa trên thông tin của dropdown (popup update)
    function searchAddressUpdate() {
        var province = $.trim($("#provinceTextUpdate").val() || "");
        var district = $.trim($("#districtTextUpdate").val() || "");
        var ward = $.trim($("#wardTextUpdate").val() || "");
        if (province && district && ward) {
            var fullAddress = ward + ", " + district + ", " + province + ", Vietnam";
            $.getJSON(
                "https://api.mapbox.com/geocoding/v5/mapbox.places/" +
                encodeURIComponent(fullAddress) +
                ".json?access_token=" +
                mapboxgl.accessToken +
                "&country=VN&limit=1",
                function (data) {
                    if (data.features && data.features.length > 0) {
                        var coordinates = data.features[0].geometry.coordinates;
                        updateMarkerAndAddressUpdate(coordinates, data.features[0].place_name);
                    } else {
                        alert("Không tìm thấy địa điểm. Hãy kiểm tra lại thông tin!");
                    }
                }
            ).fail(function (jqXHR, textStatus, errorThrown) {
                console.error("Lỗi khi tìm kiếm địa chỉ:", textStatus);
            });
        }
    }

    // Nếu cần: xử lý submit form update (popup update)
    $("form[asp-page-handler='UpdateAddress']").on("submit", function (e) {
        // Bạn có thể thực hiện kiểm tra dữ liệu trước khi submit
        console.log("Submit update address form");
    });

    /***********************
     * Các xử lý khác nếu cần (ví dụ: số điện thoại, toggle mật khẩu, …) cho popup update
     ***********************/
    // Nếu form update cũng cần xử lý số điện thoại, bạn có thể copy xử lý tương tự,
    // chỉ cần thay đổi các id (ví dụ: #phoneNumberUpdate, #countryCodeInputUpdate, …)
});
