const picker = document.getElementById("images");
const preview = document.getElementById("imagePreview");

function renderPreview() {
    preview.querySelectorAll("img").forEach(img => URL.revokeObjectURL(img.src));
    preview.replaceChildren();
    const files = Array.from(picker.files);
    picker.setCustomValidity(files.length === 1 ? "Wybierz co najmniej dwa zdjęcia." : "");
    files.forEach((file, index) => {
        const label = document.createElement("label");
        const img = document.createElement("img");
        img.src = URL.createObjectURL(file);
        img.alt = file.name;
        const radio = document.createElement("input");
        radio.type = "radio";
        radio.name = "mainIndex";
        radio.value = index;
        radio.checked = index === 0;
        label.append(img, radio, " Główne");
        preview.append(label);
    });
}

if (picker) {
    picker.addEventListener("change", renderPreview);
    renderPreview();
}

const photos = document.querySelectorAll("[data-photo]");
photos.forEach(button => {
    button.addEventListener("click", () => {
        document.getElementById("currentPhoto").src = button.dataset.photo;
        photos.forEach(item => item.setAttribute("aria-pressed", item === button));
    });
});
