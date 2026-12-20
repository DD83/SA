(function ($) {
    $.fn.Autocompletante = function (params) {
        var defaults = { urlServizio: '', ClientIdValore: '', minLength: 1 };
        var settings = $.extend({ selected: function () { } }, defaults, params);

        return this.each(function () {
            var CampoValore = $('input[id$="' + settings.ClientIdValore + '"]');
            $(this).autocomplete({
                source: function (request, response) {
                    $.ajax({
                       url: settings.urlServizio,
                       data: "{'prefix': '" + request.term + "'}",
                       dataType: "json",
                       type: "POST",
                       contentType: "application/json; charset=utf-8",
                       success: function (data) {
                           response($.map(data.d, function (item) {
                               return {
                                   label: item.split(';')[0],
                                   val: item.split(';')[1]
                               }
                           }))
                       },
                       error: function (response) { alert(response.responseText); },
                       failure: function (response) { alert(response.responseText); }
                    });
                },
                select: function (e, ui) {
                    $(this).val(ui.item.label);
                    $(CampoValore).val(ui.item.val);
                    settings.selected.call(this);
                },
                minLength: params.minLength,
                change: function (e, ui) {
                    if (!ui.item) {
                        $(this).val("");
                        $(CampoValore).val("");
                    }
                },
            });
        });
    };
})(jQuery);