
document.addEventListener("DOMContentLoaded", function () {

    const form = document.getElementById("registerForm");
    const firstName = document.getElementById("firstName");
    const middleName = document.getElementById("middleName");
    const lastName = document.getElementById("lastName");
    const contactNumber = document.getElementById("contactNumber");
    const email = document.getElementById("email");
    const password = document.getElementById("password");
    const confirmPassword = document.getElementById("confirmPassword");
    const registerButton = document.getElementById("registerButton");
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

    // Contact number formatting
    contactNumber.addEventListener("input", function () {
        this.value = this.value.replace(/\D/g, "").slice(0, 11);
    });

    function showMessage(message, type) {
        formMessage.textContent = message;
        formMessage.className = type;
    }

    function clearMessage() {
        formMessage.textContent = "";
        formMessage.className = "";

        form.querySelectorAll("input").forEach(input => {
            input.classList.remove("invalid");
        });
    }

    function validateField(input, message) {
        input.classList.add("invalid");
        showMessage(message, "error");
        input.focus();
        return false;
    }

    function validateForm() {
        clearMessage();

        const validNamePart = value =>
            value.length <= 75 && /[\p{L}]/u.test(value) &&
            /^[\p{L}\p{M} .’'-]+$/u.test(value);

        if (!validNamePart(firstName.value.trim())) {
            return validateField(firstName, "Enter a valid first name (up to 75 characters).");
        }

        if (middleName.value.trim() && !validNamePart(middleName.value.trim())) {
            return validateField(middleName, "Enter a valid middle name (up to 75 characters).");
        }

        if (!validNamePart(lastName.value.trim())) {
            return validateField(lastName, "Enter a valid last name (up to 75 characters).");
        }

        const combinedName = [firstName.value, middleName.value, lastName.value]
            .map(value => value.trim()).filter(Boolean).join(" ");
        if (combinedName.length > 150) {
            return validateField(lastName, "The combined name must not exceed 150 characters.");
        }

        if (!/^09\d{9}$/.test(contactNumber.value)) {
            return validateField(
                contactNumber,
                "Enter a valid 11-digit mobile number."
            );
        }

        if (!email.value.trim() || !email.validity.valid) {
            return validateField(
                email,
                "Enter a valid email address."
            );
        }

        if ([...password.value].length < 8) {
            return validateField(
                password,
                "Password must contain at least 8 characters."
            );
        }

        if (new TextEncoder().encode(password.value).length > 72 ||
            password.value.includes("\0")) {
            return validateField(
                password,
                "Please enter a valid password within 72 bytes."
            );
        }

        if (password.value !== confirmPassword.value) {
            return validateField(
                confirmPassword,
                "Passwords do not match."
            );
        }

        return true;
    }

    form.addEventListener("input", clearMessage);

    // Submit registration request
    form.addEventListener("submit", async function (event) {
        event.preventDefault();

        if (isSubmitting || !validateForm()) {
            return;
        }

        const registrationData = {
            firstName: firstName.value.trim(),
            middleName: middleName.value.trim(),
            lastName: lastName.value.trim(),
            contactNumber: contactNumber.value,
            email: email.value.trim(),
            password: password.value,
            confirmPassword: confirmPassword.value
        };

        isSubmitting = true;
        registerButton.disabled = true;
        registerButton.textContent = "Submitting...";

        try {
            const response = await fetch("api/register.php", {
                method: "POST",
                headers: {
                    "Content-Type": "application/json"
                },
                body: JSON.stringify(registrationData)
            });

            const result = await response.json();

            if (response.ok && result.success) {
                form.reset();
                showMessage(result.message, "success");
            } else {
                showMessage(
                    result.message || "Registration failed.",
                    "error"
                );
            }

        } catch (error) {
            showMessage(
                "Unable to complete registration. Please try again.",
                "error"
            );
        } finally {
            isSubmitting = false;
            registerButton.disabled = false;
            registerButton.textContent = "Create Account";
        }
    });

    form.noValidate = true;
    registerButton.disabled = false;

});
