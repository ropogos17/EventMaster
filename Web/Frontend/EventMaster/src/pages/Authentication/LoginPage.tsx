import styles from './LoginPage.module.css'

const LoginPage = () => (
    <>
        <div className={`bg-[--sky-blue] ${styles.upperTriangle}`}></div>
        <img src={"/menu.png"} className={"w-[40px] absolute right-4 top-8"} />
        <h1 className={"text-center text-white text-[28px] mt-2"}>Bejelentkezés</h1>

        <form className={"mx-8"}>
            <div className="flex flex-col my-5">
                <label htmlFor="email" className={"text-white text-[14px]"}>E-mail cím</label>
                <input type="email" id="email" className={"bg-[--white] outline-none rounded-[5px] mt-1 pl-2 py-1 text-[12px]"} />
            </div>
            <div className="flex flex-col my-5">
                <label htmlFor="password" className={"text-white text-[14px]"}>Jelszó</label>
                <input type="password" id="password" className={"bg-[--white] outline-none rounded-[5px] mt-1 pl-2 py-1 text-[12px]"} />
            </div>
            <button className={"my-5 w-[100%] bg-[--cyan] rounded-[5px] text-white py-1 text-[16px]"}>Bejelentkezés</button>
        </form>

        <div className={'d-flex'}>

        </div>
    </>
);

export default LoginPage;