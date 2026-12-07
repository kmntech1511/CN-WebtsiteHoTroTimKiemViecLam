const input = document.querySelector('[data-group-image-input]');
const preview = document.querySelector('[data-group-image-preview]');
const status = document.querySelector('[data-group-image-status]');
const savedImage = preview.getAttribute('src');
let previewUrl;

input.addEventListener('change', () => {
    if (previewUrl) {
        URL.revokeObjectURL(previewUrl);
        previewUrl = undefined;
    }

    const file = input.files[0];
    const imageTypes = ['image/png', 'image/jpeg', 'image/webp'];
    if (file && imageTypes.includes(file.type) && file.size <= 2 * 1024 * 1024) {
        previewUrl = URL.createObjectURL(file);
        status.textContent = 'Ảnh sẽ được cập nhật khi bạn bấm lưu.';
    } else if (file) {
        input.value = '';
        status.textContent = 'Chọn ảnh PNG, JPEG hoặc WebP tối đa 2 MB.';
    }

    const source = previewUrl || savedImage;
    if (source) {
        preview.src = source;
    } else {
        preview.removeAttribute('src');
    }

    preview.hidden = !source;
    status.hidden = !file;
});
