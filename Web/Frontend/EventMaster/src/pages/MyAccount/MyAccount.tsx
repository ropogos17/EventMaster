import React, { useEffect, useRef, useState } from "react";
import styles from "./MyAccount.module.css";
import { useAppDispatch, useAppSelector } from "../../../store/hooks.ts";
import Title from "../../components/Title/Title.tsx";
import { axiosInstance } from "../../utils/axiosInstance.ts";
import { FontAwesomeIcon } from "@fortawesome/react-fontawesome";
import { faPencil, faUser } from "@fortawesome/free-solid-svg-icons";
import Button from "../../components/Button/Button.tsx";
import Input from "../../components/Input/Input.tsx";
import axios from "axios";
import Select from "../../components/Select/Select.tsx";
import { useNavigate } from "react-router-dom";
import { logout } from "../../../store/user/slice.ts";

const MyAccount = () => {
  const navigate = useNavigate();
  const dispatch = useAppDispatch();
  const { user, accessToken } = useAppSelector((state) => state.user);
  const role = user?.role || "";
  const avatarRef = useRef<HTMLInputElement>(null);
  const [avatar, setAvatar] = useState<string | null>(null);
  const [avatarUploadError, setAvatarUploadError] = useState<string | null>(
    null,
  );

  useEffect(() => {
    if (user?.hasAvatar) {
      fetchAvatar();
    }
  }, [user]);

  const fetchAvatar = async () => {
    const res = await axiosInstance.get("/api/user/avatar", {
      headers: {
        Authorization: `Bearer ${accessToken}`,
      },
      responseType: "blob",
    });
    const imageUrl = URL.createObjectURL(res.data);
    setAvatar(imageUrl);
  };

  const handleFileChange = async (e: React.ChangeEvent<HTMLInputElement>) => {
    setAvatarUploadError(null);
    const file = e.target.files?.[0];
    if (file) {
      const formData = new FormData();
      formData.append("avatar", file);

      try {
        const res = await axiosInstance.put("/api/user/avatar", formData, {
          headers: {
            "Content-Type": "multipart/form-data",
            Authorization: `Bearer ${accessToken}`,
          },
          responseType: "blob",
        });
        const imageUrl = URL.createObjectURL(res.data);
        setAvatar(imageUrl);
      } catch (e) {
        if (axios.isAxiosError(e)) {
          switch (e.response?.data?.type) {
            case "NotFound":
            case "Unauthorized":
              navigate("/auth/login");
              dispatch(logout());
              break;
            case "InvalidFileExtension":
              setAvatarUploadError(
                "Kérem csak JPG, JPEG és PNG fájlt tölsön fel!",
              );
              break;
            case "InvalidFileSize":
              setAvatarUploadError("A kép mérete max. 2 MB lehet!");
              break;
            case "InvalidImage":
              setAvatarUploadError("A kép maximális mérete 512x512 lehet!");
              break;
            case "InternalServerError":
              setAvatarUploadError("Egyéb hiba történt!");
              break;
          }
        }
      }
    }
  };

  return (
    <div className={styles["container"]}>
      <Title styles={{ fontSize: "1.8rem" }}>Fiókom</Title>
      <Title styles={{ fontSize: "1rem", fontWeight: "400", margin: "0" }}>
        Üdv, {user?.userName} (
        {role === "Client"
          ? "Ügyfél"
          : role === "Organizer"
            ? "Szervező"
            : role}
        )
      </Title>

      <div className={styles["avatar-container"]}>
        {user?.hasAvatar ? (
          <img
            src={avatar || ""}
            alt={"User profile"}
            className={styles["avatar-image"]}
          />
        ) : (
          <div className={styles["avatar-placeholder"]}>
            <FontAwesomeIcon icon={faUser} />
          </div>
        )}
        {avatarUploadError && (
          <span className={styles["danger-text"]}>{avatarUploadError}</span>
        )}
        <Button
          buttonEvent={() => {
            avatarRef?.current?.click();
          }}
          styles={{
            backgroundColor: "var(--cyan)",
            color: "var(--white)",
            margin: "1rem 0 0 0",
            padding: "0.5rem",
          }}
        >
          <FontAwesomeIcon icon={faPencil} className={styles["pencil-icon"]} />{" "}
          Profilkép módosítása
        </Button>
        <div className="d-none">
          <Input
            type={"file"}
            id={"avatar"}
            name={"avatar"}
            ref={avatarRef}
            onChange={async (e) => {
              if (e) await handleFileChange(e);
            }}
          />
        </div>
      </div>

      <form className={styles["form"]}>
        <div className={styles["form-group"]}>
          <label htmlFor="name" className={styles["form-label"]}>
            Név
          </label>
          <Input
            type="text"
            name={"name"}
            id="name"
            styles={
              {
                //border: error ? "3px solid var(--red)" : "none",
              }
            }
            required={true}
            onChange={() => {}}
          />
        </div>

        <div className={styles["form-group"]}>
          <label htmlFor="email" className={styles["form-label"]}>
            E-mail cím
          </label>
          <Input
            type="email"
            name={"email"}
            id="email"
            styles={
              {
                //border: error ? "3px solid var(--red)" : "none",
              }
            }
            required={true}
            onChange={() => {}}
          />
        </div>
        {user?.role === "Client" || true ? (
          <>
            <div className={styles["form-group"]}>
              <label htmlFor="phone" className={styles["form-label"]}>
                Telefonszám
              </label>
              <Input
                type="tel"
                name={"phone"}
                id="phone"
                styles={
                  {
                    //border: error ? "3px solid var(--red)" : "none",
                  }
                }
                required={true}
                onChange={() => {}}
              />
            </div>
            <div className={styles["form-group"]}>
              <label htmlFor="birthDate" className={styles["form-label"]}>
                Születési dátum
              </label>
              <Input
                type="date"
                name={"birthDate"}
                id="birthDate"
                styles={
                  {
                    //border: error ? "3px solid var(--red)" : "none",
                  }
                }
                required={true}
                onChange={() => {}}
              />
            </div>
            <div className={styles["form-group"]}>
              <label htmlFor="gender" className={styles["form-label"]}>
                Nem
              </label>
              <Select
                id={"gender"}
                name={"gender"}
                onChange={() => {}}
                required={true}
                options={[
                  { id: "male", value: "Férfi" },
                  { id: "female", value: "Nő" },
                ]}
              />
            </div>
          </>
        ) : user?.role === "Organizer" ? (
          <>
            <div className={styles["form-group"]}>
              <label htmlFor="address" className={styles["form-label"]}>
                Székhely
              </label>
              <Input
                type="text"
                name={"address"}
                id="address"
                styles={
                  {
                    //border: error ? "3px solid var(--red)" : "none",
                  }
                }
                required={true}
                onChange={() => {}}
              />
            </div>
            {/* TODO: event types */}
          </>
        ) : (
          <></>
        )}
        <Button
          buttonEvent={() => {}}
          type={"submit"}
          styles={{
            backgroundColor: "var(--dark-blue)",
            color: "var(--white)",
            width: "100%",
            fontSize: "16px",
          }}
        >
          Frissítés
        </Button>
      </form>

      <div className={styles["secure"]}>
        <div className={styles["section-title"]}>
          <h2 className={styles["section-title-text"]}>Biztonság</h2>
          <div className={styles["line"]}></div>
        </div>
        <div className={styles["secure-group"]}>
          <Button
            buttonEvent={() => {}}
            styles={{
              backgroundColor: "var(--blue)",
              color: "var(--white)",
              padding: "0.5rem 1rem",
            }}
          >
            Jelszó megváltoztatása
          </Button>
          <span>Utolsó változtatás: 2024.12.20</span>
        </div>
        <div className={styles["secure-group"]}>
          <Button
            buttonEvent={() => {}}
            styles={{
              backgroundColor: "var(--blue)",
              color: "var(--white)",
              padding: "0.5rem 1rem",
            }}
          >
            Kétlépcsős azonosítás bekapcsolása
          </Button>
          <span>SMS kód, Autentikátor, Mobil app</span>
        </div>
        <div className={styles["secure-group"]}>
          <Button
            buttonEvent={() => {}}
            styles={{
              backgroundColor: "var(--red)",
              color: "var(--white)",
              padding: "0.5rem 1rem",
            }}
          >
            Fiók törlése
          </Button>
          <span>Nem visszavonható!</span>
        </div>
      </div>

      <form className={styles["form"]}>
        <div className={styles["section-title"]}>
          <h2 className={styles["section-title-text"]}>Számlázási cím</h2>
          <div className={styles["line"]}></div>
        </div>
        <div className={styles["form-group"]}>
          <label htmlFor="fullName" className={styles["form-label"]}>
            Teljes név
          </label>
          <Input
            type="text"
            name={"fullName"}
            id="fullName"
            styles={
              {
                //border: error ? "3px solid var(--red)" : "none",
              }
            }
            required={true}
            onChange={() => {}}
          />
        </div>
        <div className={styles["form-group"]}>
          <label htmlFor="country" className={styles["form-label"]}>
            Ország
          </label>
          <Select
            id={"country"}
            name={"country"}
            onChange={() => {}}
            required={true}
            options={[
              { id: "Magyarország", value: "Magyarország" },
              { id: "Németország", value: "Németország" },
            ]}
          />
        </div>
        <div className={styles["form-group-inline"]}>
          <div className={styles["group-inline"]}>
            <label htmlFor="zip" className={styles["form-label"]}>
              Irányítószám
            </label>
            <Input
              type="text"
              name={"zip"}
              id="zip"
              styles={
                {
                  //border: error ? "3px solid var(--red)" : "none",
                }
              }
              required={true}
              onChange={() => {}}
            />
          </div>
          <div className={styles["group-inline"]}>
            <label htmlFor="city" className={styles["form-label"]}>
              Település
            </label>
            <Input
              type="text"
              name={"city"}
              id="city"
              styles={
                {
                  //border: error ? "3px solid var(--red)" : "none",
                }
              }
              required={true}
              onChange={() => {}}
            />
          </div>
        </div>
        <div className={styles["form-group"]}>
          <label htmlFor="street" className={styles["form-label"]}>
            Utca, házszám
          </label>
          <Input
            type="text"
            name={"street"}
            id="street"
            styles={
              {
                //border: error ? "3px solid var(--red)" : "none",
              }
            }
            required={true}
            onChange={() => {}}
          />
        </div>
        <Button
          buttonEvent={() => {}}
          type={"submit"}
          styles={{
            backgroundColor: "var(--dark-blue)",
            color: "var(--white)",
            width: "100%",
            fontSize: "16px",
          }}
        >
          Mentés
        </Button>
      </form>

      <div className={styles["discounts"]}>
        <div className={styles["section-title"]}>
          <h2 className={styles["section-title-text"]}>Kedvezmények</h2>
          <div className={styles["line"]}></div>
        </div>
        <span>Jelenleg még nincs kedvezményed!</span>
      </div>

      <div className={styles["other-informations"]}>
        <div className={styles["section-title"]}>
          <h2 className={styles["section-title-text"]}>Egyéb információk</h2>
          <div className={styles["line"]}></div>
        </div>
      </div>
    </div>
  );
};

export default MyAccount;
