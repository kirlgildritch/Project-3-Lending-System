
document.addEventListener("DOMContentLoaded", function () {

    const form = document.getElementById("loginForm");
    const email = document.getElementById("email");
    const password = document.getElementById("password");
    const loginButton = document.getElementById("loginButton");
    const formMessage = document.getElementById("formMessage");

    let isSubmitting = false;

    // Password visibility
    document.querySelectorAll(".toggle-password").forEach(button => {
        button.addEventListener("click", function () {
            const input = document.getElementById(this.dataset.target);
            const isHidden = input.type === "password";

            input.type = isHidden ? "text" : "password";
            this.textContent = isHidden ? "Hide" : "Show";
        });
    });

    function showMessage(message, type) {
        formMessage.textContent = message;
        formMessage.className = type;
    }

    function clearMessage() {
        formMessage.textContent = "";
        formMessage.className = "";

        email.classList.remove("invalid");
        password.classList.remove("invalid");
    }

    function validateForm() {
        clearMessage();

        if (!email.value.trim() || !email.validity.valid) {
            email.classList.add("invalid");
            showMessage("Please enter a valid email address.", "error");
            email.focus();
            return false;
        }

        if (!password.value) {
            password.classList.add("invalid");
            showMessage("Please enter your password.", "error");
            password.focus();
            return false;
        }

        return true;
    }

    form.addEventListener("input", clearMessage);

    // Login submission
    form.addEventListener("submit", async function (event) {

        event.preventDefault();

        if (isSubmitting || !validateForm()) {
            return;
        }

        isSubmitting = true;
        loginButton.disabled = true;
        loginButton.textContent = "Signing in...";

        try {

            const response = await fetch("api/login.php", {
                method: "POST",
                credentials: "same-origin",
                headers: {
                    "Content-Type": "application/json"
                },
                body: JSON.stringify({
                    email: email.value.trim(),
                    password: password.value
                })
            });

            const result = await response.json();

            if (response.ok && result.success) {
                window.location.replace("dashboard.php");
                return;
            }

            showMessage(
                result.message || "Login failed.",
                "error"
            );

            password.value = "";
            password.focus();

        } catch (error) {

            showMessage(
                "Unable to sign in. Please try again.",
                "error"
            );

        } finally {

            isSubmitting = false;
            loginButton.disabled = false;
            loginButton.textContent = "Sign In";

        }
    });

    form.noValidate = true;
    loginButton.disabled = false;

});
