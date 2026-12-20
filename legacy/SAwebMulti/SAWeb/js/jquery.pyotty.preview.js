(function ($) {
    $.fn.Preview = function (params) {
        var defaults = { xOffset: 10, yOffset: 30 }
        var settings = $.extend({}, defaults, params);
        return this.each(function () {
            $(this).hover(function (e) {
                this.t = this.title;
                this.title = "";
                var c = (this.t != "") ? "<br/>" + this.t : "";
                $("body").append("<p id='preview'><img src='" + this.href + "' alt='Anteprima' />" + c + "</p>");
                $("#preview")
                    .css("top", (e.pageY - settings.xOffset) + "px")
                    .css("left", (e.pageX + settings.yOffset) + "px")
                    .fadeIn("fast");
            },
            function () {
               this.title = this.t;
               $("#preview").remove();
            });
            $(this).mousemove(function (e) {
                 $("#preview")
                     .css("top", (e.pageY - settings.xOffset) + "px")
                     .css("left", (e.pageX + settings.yOffset) + "px");
            });
        })
    };
})(jQuery);