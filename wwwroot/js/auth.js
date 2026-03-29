document.addEventListener("DOMContentLoaded", function() {

  // --- Değişkenler ---
  const regPhoneInput = document.getElementById('regPhone');
  const loginForm = document.getElementById('loginForm');
  const registerForm = document.getElementById('registerForm');
  
  const loginSecQuestion = document.getElementById('loginSecQuestion');
  const regSecQuestion = document.getElementById('regSecQuestion');
  
  const loginSecAnswerInput = document.getElementById('loginSecAnswer');
  const regSecAnswerInput = document.getElementById('regSecAnswer');

  const successMessage = document.getElementById('successMessage');
  const loginTab = document.getElementById('loginTab');
  const loginTabContent = document.getElementById('loginTabContent');

  let loginCorrectAnswer = 0;
  let regCorrectAnswer = 0;

  // --- Fonksiyonlar ---
  function generateMathQuestion() {
    const num1 = Math.floor(Math.random() * 10) + 1;
    const num2 = Math.floor(Math.random() * 10) + 1;
    return {
      question: `${num1} + ${num2}`,
      answer: num1 + num2
    };
  }

  function setupSecurityQuestions() {
    if (loginSecQuestion) {
      const q1 = generateMathQuestion();
      loginSecQuestion.textContent = `${q1.question} = ?`;
      loginCorrectAnswer = q1.answer;
    }
    
    if (regSecQuestion) {
      const q2 = generateMathQuestion();
      regSecQuestion.textContent = `${q2.question} = ?`;
      regCorrectAnswer = q2.answer;
    }
  }

  // --- Olay Dinleyicileri ---

  // Telefon Numarası Kısıtlaması
  if (regPhoneInput) {
      regPhoneInput.addEventListener('keydown', function(event) {
        if (event.ctrlKey || event.metaKey) { return; }
        const allowedKeys = ["0", "1", "2", "3", "4", "5", "6", "7", "8", "9", "Backspace", "Delete", "Tab", "ArrowLeft", "ArrowRight"];
        let isKeyAllowed = false;
        for (let i = 0; i < allowedKeys.length; i++) {
          if (event.key === allowedKeys[i]) { isKeyAllowed = true; break; }
        }
        if (!isKeyAllowed) { event.preventDefault(); }
      });
  }

  // Giriş Yap Formu (Veritabanı Bağlantılı)
  if (loginForm) {
      loginForm.addEventListener('submit', function(event) {
          const userAnswer = parseInt(loginSecAnswerInput.value, 10);
          
          if (userAnswer !== loginCorrectAnswer) {
              // Cevap YANLIŞSA: Formun C# tarafına gitmesini ENGELLER
              event.preventDefault(); 
              alert("Güvenlik sorusu yanlış! Lütfen işlemi doğru yapın.");
              setupSecurityQuestions();
              loginSecAnswerInput.value = '';
          } else {
              // Cevap DOĞRUYSA: Formun gönderilmesine izin veriyoruz.
              // DÜZELTME: Bazı tarayıcılarda garanti olması için submit tetiklenebilir.
              console.log("Matematik doğru, veritabanı kontrolü yapılıyor...");
          }
      });
  }

  // Üye Ol Formu
  if (registerForm) {
      registerForm.addEventListener('submit', function(event) {
          const userAnswer = parseInt(regSecAnswerInput.value, 10);
          
          if (userAnswer !== regCorrectAnswer) {
              event.preventDefault(); 
              alert("Robot kontrolü başarısız!");
              setupSecurityQuestions();
          } else {
              // Kayıt olma kısmı şimdilik sadece görsel mesaj verir.
              // DÜZELTME: Veritabanına ekleme yapılabilmesi için simülasyon mesajından sonra preventDefault ÇALIŞTIRILMAMALIDIR.
              console.log("Robot kontrolü başarılı, kayıt gönderiliyor...");
              // alert("Kayıt başarılı! (Simüle edildi)"); // Bu satır bazen formun gitmesini engeller, istersen kaldırabilirsin.
          }
      });
  }

  // --- Başlangıç ---
  setupSecurityQuestions();
});