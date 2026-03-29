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
      const q1 = generateMathQuestion();
      loginSecQuestion.textContent = `${q1.question} = ?`;
      loginCorrectAnswer = q1.answer;
      
      const q2 = generateMathQuestion();
      regSecQuestion.textContent = `${q2.question} = ?`;
      regCorrectAnswer = q2.answer;
    }

    // --- Olay Dinleyicileri (Event Listeners) ---

    // Telefon Numarası: type="text" ama sadece sayı girilsin (FOR DÖNGÜSÜ İLE)
    regPhoneInput.addEventListener('keydown', function(event) {
      if (event.ctrlKey || event.metaKey) { return; }
      
      const allowedKeys = [
        "0", "1", "2", "3", "4", "5", "6", "7", "8", "9",
        "Backspace", "Delete", "Tab", "ArrowLeft", "ArrowRight"
      ];
      
      let isKeyAllowed = false;
      
      for (let i = 0; i < allowedKeys.length; i++) {
        if (event.key === allowedKeys[i]) {
          isKeyAllowed = true;
          break; 
        }
      }

      if (!isKeyAllowed) {
        event.preventDefault();
      }
    });


    // Register (Kayıt Ol) Formu: submit eventi
    registerForm.addEventListener('submit', function(event) {
      event.preventDefault(); 
      const userAnswer = parseInt(regSecAnswerInput.value, 10);
      
      if (userAnswer !== regCorrectAnswer) {
        alert("Robot kontrolü başarısız! Lütfen işlemi doğru yapın.");
        setupSecurityQuestions();
        regSecAnswerInput.value = '';
      } else {
        // BAŞARILI DURUM (Kayıt)
        loginTab.style.display = 'none';
        loginTabContent.style.display = 'none';
        
        // <<< 1. ÖNEMLİ SATIR (Durumu kaydet) >>>
        sessionStorage.setItem('isLoggedIn', 'true'); 
        
        successMessage.textContent = 'Kayıt başarılı! Aramıza hoş geldiniz. Yönlendiriliyorsunuz...';
        successMessage.classList.remove('d-none');
        
        setTimeout(() => {
          window.location.href = 'index.html';
        }, 2000); 
      }
    });

    // Giriş Yap Formu: submit eventi
    loginForm.addEventListener('submit', function(event) {
      event.preventDefault(); 
      const userAnswer = parseInt(loginSecAnswerInput.value, 10);
      
      if (userAnswer !== loginCorrectAnswer) {
        alert("Güvenlik sorusu yanlış! Lütfen işlemi doğru yapın.");
        setupSecurityQuestions();
        loginSecAnswerInput.value = '';
      } else {
        // BAŞARILI DURUM (Giriş)
        loginTab.style.display = 'none';
        loginTabContent.style.display = 'none';
        
        // <<< 2. ÖNEMLİ SATIR (Durumu kaydet) >>>
        sessionStorage.setItem('isLoggedIn', 'true');

        successMessage.textContent = 'Giriş başarılı! Anasayfaya yönlendiriliyorsunuz...';
        successMessage.classList.remove('d-none');
        
        setTimeout(() => {
          window.location.href = 'index.html'; 
        }, 2000);
      }
    });

    // --- Başlangıç ---
    setupSecurityQuestions();
  });
