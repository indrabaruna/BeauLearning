// script.js
// File ini mengatur apa yang terjadi saat kita berinteraksi dengan halaman:
// - saat form di-submit, kirim file ke server
// - saat berhasil, tampilkan gambar/video di tengah halaman

const form = document.getElementById('upload-form');
const input = document.getElementById('media-input');
const stage = document.getElementById('media-stage');
const statusMessage = document.getElementById('status-message');

// Tampilkan gambar atau video di #media-stage
function showMedia(info) {
  stage.innerHTML = '';

  if (info.type === 'video') {
    const video = document.createElement('video');
    video.src = info.url;
    video.controls = true;
    video.autoplay = true;
    video.loop = true;
    stage.appendChild(video);
  } else {
    const img = document.createElement('img');
    img.src = info.url;
    stage.appendChild(img);
  }
}

// Saat halaman pertama kali dibuka, cek apakah sudah ada upload sebelumnya
async function loadCurrentMedia() {
  const response = await fetch('/current');
  const info = await response.json();
  if (info) {
    showMedia(info);
  }
}

// Saat tombol "Upload" ditekan
form.addEventListener('submit', async (event) => {
  event.preventDefault();

  if (!input.files[0]) {
    return;
  }

  const formData = new FormData();
  formData.append('media', input.files[0]);

  statusMessage.textContent = 'Sedang mengupload...';

  try {
    const response = await fetch('/upload', {
      method: 'POST',
      body: formData,
    });

    if (!response.ok) {
      throw new Error('Upload gagal');
    }

    const info = await response.json();
    showMedia(info);
    statusMessage.textContent = 'Berhasil diupload!';
    form.reset();
  } catch (error) {
    statusMessage.textContent = 'Terjadi kesalahan: ' + error.message;
  }
});

loadCurrentMedia();
