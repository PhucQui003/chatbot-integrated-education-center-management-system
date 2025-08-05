// global variables
var listOfMark = [];

const saveRecord = document.querySelectorAll('.save-record');

for (var i = 0; i < saveRecord.length; i++) {
    saveRecord[i].addEventListener('click', (e) => {
        e.preventDefault();
        var student = e.currentTarget.closest('.student-row');
        console.log(student);
        if (student != null) {
            var studentID = student.getAttribute('data-id');
            var word = student.querySelector('.word');
            var excel = student.querySelector('.excel');
            var powerpoint = student.querySelector('.powerpoint');
            var access = student.querySelector('.access');

            //if (listening.value == "") {
            //    listening.focus();
            //    return;
            //}

            // disable after completed
            word.disabled = true;
            excel.disabled = true;
            powerpoint.disabled = true;
            access.disabled = true;

            listOfMark.push({
                id: studentID,
                word: word.value,
                excel: excel.value,
                powerpoint: powerpoint.value,
                access: access.value
            });
            e.currentTarget.classList.add('d-none');
        }
    })
}

const submitBtn = document.querySelector('#submit');
submitBtn.addEventListener('click', (e) => {
    e.preventDefault();
    axios.post('/Mark/EnterScoreIT', listOfMark)
        .then(function (response) {
            console.log(response);
        })
        .catch(function (error) {
            console.log(error);
        });
})