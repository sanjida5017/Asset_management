$(document).ready(function () {
    $('#account').on('submit', function (e) {
        e.preventDefault(); // Prevent the default form submission

        var form = $(this);
        var url = form.attr('action');

        $.ajax({
            type: "POST",
            url: url,
            data: form.serialize(), // Serialize the form data
            success: function (data) {
                if (data.success) {
                    // Redirect to the dashboard on success
                    window.location.href = data.redirectUrl;
                } else {
                    // Display an error message
                    var errorSummary = $('.text-danger[role="alert"]');
                    errorSummary.empty(); // Clear previous errors
                    errorSummary.append('<p>' + data.message + '</p>');
                }
            },
            error: function (xhr, status, error) {
                // Handle AJAX errors
                console.error("An error occurred: " + status + " " + error);
                var errorSummary = $('.text-danger[role="alert"]');
                errorSummary.empty();
                errorSummary.append('<p>An unexpected error occurred. Please try again.</p>');
            }
        });
    });
});