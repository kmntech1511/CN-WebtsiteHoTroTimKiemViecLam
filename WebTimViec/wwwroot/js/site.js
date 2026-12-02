document.addEventListener('DOMContentLoaded', () => {
    const photoPicker = document.querySelector('.profile-photo-picker');
    if (photoPicker) {
        const photoInput = photoPicker.querySelector('input[type="file"]');
        const photoPreview = photoPicker.querySelector('.profile-photo-preview');
        const photoStatus = document.querySelector('[data-avatar-status]');
        const savedPhoto = photoPreview.getAttribute('src');
        let previewUrl;

        photoInput.addEventListener('change', () => {
            if (previewUrl) {
                URL.revokeObjectURL(previewUrl);
                previewUrl = undefined;
            }

            const file = photoInput.files[0];
            const acceptedTypes = ['image/png', 'image/jpeg', 'image/webp'];
            if (file && file.size <= 2 * 1024 * 1024 && acceptedTypes.includes(file.type)) {
                previewUrl = URL.createObjectURL(file);
                photoStatus.textContent = 'Ảnh mới sẽ được cập nhật khi bạn bấm Lưu thông tin.';
            } else if (file) {
                photoInput.value = '';
                photoStatus.textContent = 'Chọn ảnh PNG, JPEG hoặc WebP tối đa 2 MB.';
            }

            const photoUrl = previewUrl || savedPhoto;
            photoPreview.hidden = !photoUrl;
            if (photoUrl) {
                photoPreview.src = photoUrl;
            } else {
                photoPreview.removeAttribute('src');
            }

            photoStatus.hidden = !file;
        });
    }

    const profileMenu = document.querySelector('.profile-menu');
    const profileTrigger = profileMenu?.querySelector('.profile-trigger');
    const profileDropdown = profileMenu?.querySelector('.profile-dropdown');

    if (profileTrigger && profileDropdown) {
        let openedByHover = false;

        profileTrigger.addEventListener('pointerenter', (event) => {
            if (event.pointerType === 'mouse' && !profileMenu.open) {
                profileMenu.open = true;
                openedByHover = true;
            }
        });

        profileMenu.addEventListener('pointerleave', (event) => {
            if (event.pointerType !== 'mouse' || !openedByHover) {
                return;
            }

            if (!profileDropdown.contains(document.activeElement)) {
                profileMenu.open = false;
            }

            openedByHover = false;
        });

        profileTrigger.addEventListener('click', () => {
            openedByHover = false;
        });

        profileMenu.addEventListener('keydown', (event) => {
            if (event.key === 'Escape' && profileMenu.open) {
                profileMenu.open = false;
                openedByHover = false;
                profileTrigger.focus();
            }
        });
    }

    const toggle = document.querySelector('.menu-toggle');
    const nav = document.querySelector('.main-nav');
    const actions = document.querySelector('.nav-actions');
    if (!toggle) return;
    toggle.addEventListener('click', () => {
        const open = nav.classList.toggle('open');
        actions.classList.toggle('open', open);
        toggle.setAttribute('aria-expanded', open.toString());
    });
});
