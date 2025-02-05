$(document).ready(function () {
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

    var apiUrl = "https://vietnam-administrative-division-json-server-swart.vercel.app";
    var apiEndpointDistrict = apiUrl + "/district/?idProvince=";
    var apiEndpointCommune = apiUrl + "/commune/?idDistrict=";
    var overlay;

    function disableMapWithBlur() {
        if (!overlay) {
            overlay = document.createElement('div');
            overlay.style.position = 'absolute';
            overlay.style.top = '0';
            overlay.style.left = '0';
            overlay.style.width = '100%';
            overlay.style.height = '100%';
            overlay.style.backgroundColor = 'rgba(255, 255, 255, 0.5)'; // Lớp phủ mờ nhẹ
            overlay.style.backdropFilter = 'blur(5px)'; // Hiệu ứng blur
            overlay.style.pointerEvents = 'all';  // Ngăn mọi sự kiện
            overlay.style.zIndex = 9999; // Đảm bảo nằm trên cùng

            // Thêm lớp phủ vào bản đồ
            document.getElementById('map').appendChild(overlay);
        }
    }
    function enableMap() {
        if (overlay) {
            overlay.remove();
            overlay = null;
        }
    }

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
        disableMapWithBlur();
    });

    function closePopup() {
        $popup.hide();
        $overlay.hide();
        hideMarker();
    }
    function hideMarker() {
        if (marker) {
            marker.getElement().style.display = 'none';
        }
    }
    function showMarker() {
        if (marker) {
            marker.getElement().style.display = 'block';
        }
    }

    $("#closePopup").on("click", closePopup);
    $overlay.on("click", closePopup);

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
        // Kiểm tra tọa độ với Bounding Box
        if (checkPointInPolygon(coordinates, polygonCordinate)) {

            // Nếu tọa độ nằm trong Bounding Box, cập nhật marker và di chuyển bản đồ\
            marker.setLngLat(coordinates).addTo(map);
            var $geocoderInput = $(".mapboxgl-ctrl-geocoder input");
            if ($geocoderInput.length) {
                $geocoderInput.val(address);
            }
            $("#selectedAddress").val(address);
            map.flyTo({ center: coordinates, zoom: 14 });
        } else {
            alert("The address is not in the selected area!");
        }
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

    // Tìm kiếm địa chỉ dựa trên thông tin Tỉnh, Quận, Phường\
    var polygonCordinate;
    function searchAddress() {
        var province = $.trim($("#provinceText").val() || "");
        var district = $.trim($("#districtText").val() || "");
        var ward = $.trim($("#wardText").val() || "");

        if (province && district && ward) {
            enableMap();
            showMarker();

            var fullAddress = ward + ", " + district + ", " + province + ", Vietnam";

            // Lấy Bounding Box từ Nominatim API
            getPolygon(fullAddress).then(function (polygon) {
                if (polygon) {
                    showValidAreaOnMap(polygon);
                    polygonCordinate = polygon;
                    // Tìm kiếm địa chỉ và tọa độ từ Mapbox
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
                } else {
                    alert("Không thể lấy dữ liệu biên giới khu vực.");
                }
            });
        }
    }


    function getPolygon(fullAddress) {
        var nominatimUrl = "https://nominatim.openstreetmap.org/search?format=json&addressdetails=1&polygon_geojson=1&q=" + encodeURIComponent(fullAddress);

        return $.getJSON(nominatimUrl).then(function (data) {
            // Kiểm tra và xử lý dữ liệu trả về từ Nominatim
            if (data && data.length > 0) {
                return convertToGeoJsonNominatim(data);
            } else {
                throw new Error("Không tìm thấy dữ liệu biên giới khu vực.");
            }
        });
    }

    function checkPointInPolygon(coordinates, polygonGeoJson) {
        var point = turf.point(coordinates);

        // Kiểm tra từng polygon trong tập dữ liệu
        return polygonGeoJson.features.some(feature => {
            return turf.booleanPointInPolygon(point, feature.geometry);
        });
    }

    function showValidAreaOnMap(polygonGeoJson) {
        if (map.getSource("validArea")) {
            map.getSource("validArea").setData(polygonGeoJson);
        } else {
            map.addSource("validArea", {
                "type": "geojson",
                "data": polygonGeoJson
            });

            map.addLayer({
                "id": "validAreaLayer",
                "type": "fill",
                "source": "validArea",
                "layout": {},
                "paint": {
                    "fill-color": "#00FF00",
                    "fill-opacity": 0.3
                }
            });
        }
    }

    function convertToGeoJsonNominatim(data) {
        var geoJson = {
            "type": "FeatureCollection",
            "features": []
        };

        data.forEach(function (item) {
            if (item.geojson && item.geojson.type === "Polygon") {
                geoJson.features.push({
                    "type": "Feature",
                    "geometry": item.geojson
                });
            }
        });

        return geoJson;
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

    var apiUrl = "https://vietnam-administrative-division-json-server-swart.vercel.app";
    var apiEndpointDistrict = apiUrl + "/district/?idProvince=";
    var apiEndpointCommune = apiUrl + "/commune/?idDistrict=";
    var markerUpdate = new mapboxgl.Marker();
    var polygonCordinate;
    function moveToAddress(address, polygonAddress) {
        const mapboxAccessToken = 'pk.eyJ1IjoicHRjaGQwMyIsImEiOiJjbTZobXFrcnMwM292MnFxMHg2NzVhOWlhIn0.IHs4mXuTPnAdKeZa4jRTtA'; // Thay thế bằng Access Token của bạn
        const url = `https://api.mapbox.com/geocoding/v5/mapbox.places/${encodeURIComponent(address)}.json?access_token=${mapboxAccessToken}&country=VN&limit=1`;

        // Gửi yêu cầu đến Mapbox Geocoding API
        getPolygon(polygonAddress).then(function (polygon) {
            if (polygon) {
                showValidAreaOnMap(polygon);
                polygonCordinate = polygon;

                $.ajax({
                    url: url,
                    method: 'GET',
                    success: function (data) {
                        if (data.features && data.features.length > 0) {
                            // Lấy tọa độ từ kết quả tìm kiếm
                            const coordinates = data.features[0].geometry.coordinates;

                            // Di chuyển bản đồ đến tọa độ
                            mapUpdate.flyTo({
                                center: coordinates,
                                zoom: 12 // Thay đổi mức độ zoom nếu cần
                            });

                            // Thêm marker tại vị trí tìm thấy
                            markerUpdate
                                .setLngLat(coordinates)
                                .addTo(mapUpdate);
                        } else {
                            alert('Không tìm thấy địa chỉ!');
                        }
                    },
                    error: function (error) {
                        console.error('Lỗi khi tìm kiếm địa chỉ:', error);
                    }
                });
            }
        });
    }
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

     function selectOptionByText(selectId, text) {
         const selectElement = document.getElementById(selectId);
         for (const option of selectElement.options) {
             if (option.text.trim() === text.trim()) {
                 selectElement.value = option.value;
                 return;
             }
         }
     }

    $(".showPopupUpdate").on("click", async function () {
        var id = $(this).data("id");
        var updateAddress = addressList.find(address => address.addressId === id) || null;
        $("#AddressId").val(id);
        if (!updateAddress) {
            console.error("Không tìm thấy địa chỉ với id: ", id);
            return;
        }

        // Hiển thị modal
        $("#addressPopupUpdate").modal("show");
        // Ẩn phần searchLocation nếu cần

        try {
            // Đổ danh sách Tỉnh/Thành cho popup update
            await fetchProvinces("#city-province-update");
            $('#fullNameUpdate').val(updateAddress.fullName);
            $('#phoneNumberUpdate').val(updateAddress.phoneNumber);
            $('#specificAddressUpdate').val(updateAddress.specificAddress);
            $("#searchLocationUpdate > div > input").val(updateAddress.mapLocation);
            selectOptionByText('city-province-update', updateAddress.province);
            $("#provinceTextUpdate").val($("#city-province-update option:selected").text());

            // Lấy district list sau khi province được chọn
            var idProvince = $("#city-province-update").val();
            var districtList = await getDistrict(idProvince);
            var outputDistrict = "<option value='0' disabled selected>Select District...</option>";

            $.each(districtList, function (i, district) {
                if (district.idProvince === idProvince) {
                    outputDistrict += "<option value='" + district.idDistrict + "'>" + district.name + "</option>";
                }
            });
            $("#district-town-update").html(outputDistrict);
            selectOptionByText('district-town-update', updateAddress.district);
            $("#districtTextUpdate").val($("#district-town-update option:selected").text());

            // Lấy commune list sau khi district được chọn
            var idDistrict = $("#district-town-update").val();
            var communeList = await getCommune(idDistrict);
            var outputCommune = "<option value='0' disabled selected>Select Ward/Commune...</option>";

            $.each(communeList, function (i, commune) {
                if (commune.idDistrict === idDistrict) {
                    outputCommune += "<option value='" + commune.idCommune + "'>" + commune.name + "</option>";
                }
            });
            $("#ward-commune-update").html(outputCommune);
            selectOptionByText('ward-commune-update', updateAddress.ward);
            $("#wardTextUpdate").val($("#ward-commune-update option:selected").text());

            var fullAddress = updateAddress.ward + ", " + updateAddress.district + ", " + updateAddress.province + ", Vietnam";
            moveToAddress(updateAddress.mapLocation, fullAddress);
        } catch (error) {
            console.error("Có lỗi xảy ra: ", error);
        }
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

    function updateMarkerAndAddressUpdate(coordinates, address) {
        // Hiển thị marker và cập nhật vị trí
        if (checkPointInPolygon(coordinates, polygonCordinate)) {
            markerUpdate.setLngLat(coordinates);
            markerUpdate.getElement().style.display = "block";
            var $geocoderInputUpdate = $(".mapboxgl-ctrl-geocoder input");
            if ($geocoderInputUpdate.length) {
                $geocoderInputUpdate.val(address);
            }
            $("#selectedAddressUpdate").val(address);
            mapUpdate.flyTo({ center: coordinates, zoom: 14 });
        } else {
            alert("Địa chỉ không nằm trong khu vực được chọn!");
        }
    }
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
            getPolygon(fullAddress).then(function (polygon) {
                showValidAreaOnMap(polygon);
                polygonCordinate = polygon;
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
            });
        }
    }

    function getPolygon(fullAddress) {
        var nominatimUrl = "https://nominatim.openstreetmap.org/search?format=json&addressdetails=1&polygon_geojson=1&q=" + encodeURIComponent(fullAddress);

        return $.getJSON(nominatimUrl).then(function (data) {
            if (data && data.length > 0) {
                return convertToGeoJsonNominatim(data);
            } else {
                throw new Error("Không tìm thấy dữ liệu biên giới khu vực.");
            }
        });
    }
    function checkPointInPolygon(coordinates, polygonGeoJson) {
        var point = turf.point(coordinates);
        return polygonGeoJson.features.some(feature => {
            return turf.booleanPointInPolygon(point, feature.geometry);
        });
    }
    function showValidAreaOnMap(polygonGeoJson) {
        if (mapUpdate.getSource("validArea")) {
            mapUpdate.getSource("validArea").setData(polygonGeoJson);
        } else {
            mapUpdate.addSource("validArea", {
                "type": "geojson",
                "data": polygonGeoJson
            });

            mapUpdate.addLayer({
                "id": "validAreaLayer",
                "type": "fill",
                "source": "validArea",
                "layout": {},
                "paint": {
                    "fill-color": "#00FF00",
                    "fill-opacity": 0.3
                }
            });
        }
    }
    function convertToGeoJsonNominatim(data) {
        var geoJson = {
            "type": "FeatureCollection",
            "features": []
        };

        data.forEach(function (item) {
            if (item.geojson && item.geojson.type === "Polygon") {
                geoJson.features.push({
                    "type": "Feature",
                    "geometry": item.geojson
                });
            }
        });

        return geoJson;
    }
});
