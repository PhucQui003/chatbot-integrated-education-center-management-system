const allRegisterButton = document.querySelectorAll('.register');
for (var i = 0; i < allRegisterButton.length; i++) {
    allRegisterButton[i].addEventListener('click', (e) => {
        e.preventDefault();
        const name = e.currentTarget.getAttribute('data-name');
        const id = e.currentTarget.getAttribute('data-id');
        Swal.fire({
            title: 'Xác nhận đăng kí?',
            text: `Xác nhận đăng kí tham gia lớp học ${name}`,
            icon: 'warning',
            showCancelButton: true,
            confirmButtonColor: '#3085d6',
            cancelButtonColor: '#d33',
            confirmButtonText: 'Xác nhận!'
        }).then((result) => {
            if (result.isConfirmed) {
                axios({
                    method: 'get',
                    url: `/CourseRegister/Register/${id}`,
                })
                    .then(function (response) {
                        console.log("OK");
                    });
            }
        })
    })
}