// global variables
var listOfMark = [];

const saveRecord = document.querySelectorAll('.save-record');

for (var i = 0; i < saveRecord.length; i++) {
    saveRecord[i].addEventListener('click', (e) => {
        e.preventDefault();
        var student = e.currentTarget.closest('.student-row');
        if (student != null) {
            var studentID = student.getAttribute('data-id');
            var listening = student.querySelector('.listening');
            var speaking = student.querySelector('.speaking');
            var reading = student.querySelector('.reading');
            var writting = student.querySelector('.writting');

            //if (listening.value == "") {
            //    listening.focus();
            //    return;
            //}

            // disable after completed
            listening.disabled = true;
            speaking.disabled = true;
            reading.disabled = true;
            writting.disabled = true;

            listOfMark.push({
                id: studentID,
                listening: listening.value,
                speaking: speaking.value,
                reading: reading.value,
                writting: writting.value
            });
            e.currentTarget.classList.add('d-none');
        }
    })
}

const submitBtn = document.querySelector('#submit');
submitBtn.addEventListener('click', (e) => {
    e.preventDefault();
    axios.post('/Mark/EnterScoreEnglish', listOfMark)
        .then(function (response) {
            console.log(response);
        })
        .catch(function (error) {
            console.log(error);
        });
})