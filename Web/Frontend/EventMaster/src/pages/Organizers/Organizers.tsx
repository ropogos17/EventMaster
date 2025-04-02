import styles from "./Organizers.module.css";
import Title from "../../components/Title/Title.tsx";
import { useAppDispatch, useAppSelector } from "../../../store/hooks.ts";
import Select from "../../components/Select/Select.tsx";
import { FontAwesomeIcon } from "@fortawesome/react-fontawesome";
import { faSliders } from "@fortawesome/free-solid-svg-icons";
import Input from "../../components/Input/Input.tsx";
import { useEffect, useRef, useState } from "react";
import ShortInfoCard from "../../components/ShortInfoCard/ShortInfoCard.tsx";
import { fetchOrganizers, Organizer } from "../../../store/organizers/slice.ts";
import Modal from "../../components/Modal/Modal.tsx";
import RatingStars from "../../components/RatingStars/RatingStars.tsx";
import ReviewCard from "../../components/ReviewCard/ReviewCard.tsx";
import ContactInfos from "../../components/ContactInfos/ContactInfos.tsx";
import Button from "../../components/Button/Button.tsx";
import { useNavigate } from "react-router-dom";

const Organizers = () => {
  const { organizers } = useAppSelector((state) => state.organizers);
  const { user, chats } = useAppSelector((state) => state.user);
  const [selectedFilterCategory, setSelectedFilterCategory] = useState<
    string | null
  >(null);
  const [detailedNameValue, setDetailedNameValue] = useState<string | null>(
    null,
  );
  const [sliderValue, setSliderValue] = useState<number>(1);
  const [showDetailedSearch, setShowDetailedSearch] = useState(false);
  const [chosenOrganizer, setChosenOrganizer] = useState<Organizer | null>(
    null,
  );
  const modalRef = useRef<HTMLDialogElement | null>(null);
  const navigate = useNavigate();

  const dispatch = useAppDispatch();

  useEffect(() => {
    dispatch(fetchOrganizers());
  }, []);

  const getReviewText = (rating: number) => {
    if (rating >= 1.0 && rating < 2.0) {
      return "Gyenge";
    } else if (rating >= 2.0 && rating < 2.5) {
      return "Átlag alatti";
    } else if (rating >= 2.5 && rating < 3.5) {
      return "Megfelelő";
    } else if (rating >= 3.5 && rating < 4.5) {
      return "Nagyon jó";
    } else if (rating >= 4.5 && rating <= 5.0) {
      return "Kiváló";
    } else {
      return "Nincs értékelés";
    }
  };

  const filteredOrganizers: Organizer[] =
    organizers?.filter(
      (organizer) =>
        ((organizer.reviews.rating === -1 && sliderValue === 1) ||
          organizer.reviews.rating >= sliderValue) &&
        (!detailedNameValue ||
          organizer.userName.toLowerCase().includes(detailedNameValue)) &&
        (!selectedFilterCategory ||
          organizer.eventTypes?.includes(selectedFilterCategory)),
    ) || [];

  const eventTypes: string[] = [
    ...new Set(
      (organizers ?? []).flatMap((organizer) => organizer.eventTypes ?? []),
    ),
  ];

  return (
    <div className={styles["container"]}>
      <Modal
        modalRef={modalRef}
        title={chosenOrganizer?.userName || ""}
        type={"bookedEvent"}
        titleFontSize={"1.6rem"}
        backButtonFontSize={"1.8rem"}
      >
        <div className={styles["modal-main-stars"]}>
          <RatingStars rating={chosenOrganizer?.reviews.rating || -1} />
        </div>

        <div className={styles["infos"]}>
          <div className={styles["description"]}>
            {chosenOrganizer?.description && (
              <>
                <h2 className={styles["subtitle"]}>Leírás</h2>
                <p className={styles["info-text"]}>
                  {chosenOrganizer?.description || ""}
                </p>
              </>
            )}
            <div className={styles["additional-data"]}>
              <h3>
                <span className={styles["additional-info-title"]}>
                  Eddig rendezett események:
                </span>{" "}
                {chosenOrganizer?.allEvents || 0} db
              </h3>
              <h3>
                <span className={styles["additional-info-title"]}>
                  Rendezvényfajták:
                </span>{" "}
                {chosenOrganizer?.eventTypes?.join(", ") || "-"}
              </h3>
            </div>
          </div>

          <div className={styles["contact"]}>
            <h2 className={styles["subtitle"]}>Kapcsolat</h2>
            <ContactInfos chosenOrganizer={chosenOrganizer} />
          </div>
        </div>

        <div className={styles["avg-review"]}>
          <h2>Értékelés</h2>
          <div className={styles["review-data"]}>
            <span className={styles["review-number"]}>
              {chosenOrganizer?.reviews.rating === -1
                ? "0.0"
                : chosenOrganizer?.reviews.rating}
            </span>
            <RatingStars rating={chosenOrganizer?.reviews.rating || -1} />
            <span className={styles["review-text"]}>
              {getReviewText(chosenOrganizer?.reviews.rating || -1)}
            </span>
          </div>
        </div>

        <div className={styles["reviews"]}>
          <h2>Vélemények</h2>
          {chosenOrganizer?.reviews?.ratings?.length ? (
            chosenOrganizer?.reviews?.ratings?.map((review) => (
              <ReviewCard
                key={review.id}
                userName={review.userName}
                comment={review.comment || ""}
                ratingValue={review.ratingValue}
              />
            ))
          ) : (
            <span className={styles["no-review"]}>
              Még nincs egy értékelés sem!
            </span>
          )}
        </div>

        {user?.role === "Client" && (
          <div className={styles["buttons"]}>
            <Button
              buttonEvent={() => {
                const found = chats
                  ?.filter((chat) => !!chat.partner)
                  ?.find(
                    (chat) => chat.partner.organizerId === chosenOrganizer?.id,
                  );
                navigate(`/chat/${found ? found?.id : -1}`, {
                  state: {
                    newPartnerId: !found
                      ? chosenOrganizer?.id?.toString()
                      : null,
                    newPartnerUsername: chosenOrganizer?.userName,
                  },
                });
              }}
              styles={{
                backgroundColor: "var(--bright-green)",
                color: "var(--white)",
                padding: "0.5rem 2rem",
              }}
            >
              Chat
            </Button>
            <Button
              buttonEvent={() => {
                modalRef?.current?.close();
              }}
              styles={{
                backgroundColor: "var(--blue)",
                color: "var(--white)",
                padding: "0.5rem 2rem",
              }}
            >
              Bezárás
            </Button>
          </div>
        )}
      </Modal>

      <Title styles={{ fontSize: "1.8rem" }}>Szervezők</Title>
      <div className={styles["search-container"]}>
        <span className={styles["search-label"]}>Szűrés</span>
        <div className={styles["main-search-field"]}>
          <Select
            name={"type"}
            defaultValue={""}
            options={[
              {
                id: "",
                value: "Minden kategória",
              },
              ...eventTypes.map((eventType) => ({
                id: eventType,
                value: eventType,
              })),
            ]}
            styles={{ width: "85%" }}
            onChange={(e) => {
              if (e) setSelectedFilterCategory(e.target.value);
            }}
          />
          <FontAwesomeIcon
            icon={faSliders}
            style={{ fontSize: "1.5rem", cursor: "pointer" }}
            onClick={() => setShowDetailedSearch(!showDetailedSearch)}
          />
        </div>
        {showDetailedSearch && (
          <div className={styles["other-search-fields"]}>
            <div className={styles["search-field"]}>
              <span className={styles["search-label"]}>Név</span>
              <Input
                type={"text"}
                name={"name"}
                defaultValue={detailedNameValue || ""}
                onChange={(e) => {
                  if (e) setDetailedNameValue(e.target.value);
                }}
              />
            </div>
            <div className={styles["search-field"]}>
              <span className={styles["search-label"]}>
                Minimum értékelés ({sliderValue})
              </span>
              <Input
                type={"range"}
                min={1}
                max={5}
                step={0.1}
                defaultValue={sliderValue}
                name={"minStars"}
                styles={{
                  border: "none",
                }}
                onChange={(e) => {
                  if (e) setSliderValue(parseFloat(e.target.value));
                }}
              />
            </div>
          </div>
        )}
      </div>

      {organizers ? (
        <div className={styles["organizers"]}>
          {filteredOrganizers.map((organizer) => {
            return (
              <div className={styles["organizer-item"]} key={organizer.id}>
                <ShortInfoCard
                  type={"dark"}
                  key={organizer.id}
                  organizer={organizer}
                  title={organizer.userName}
                  modalRef={modalRef}
                  setChosenOrganizer={setChosenOrganizer}
                >
                  <RatingStars rating={organizer.reviews.rating} />
                </ShortInfoCard>
              </div>
            );
          })}
        </div>
      ) : (
        <div className={styles["organizers"]}>
          <span className={styles["not-found"]}>
            Nincs a feltételek szerint megjeleníthető szervező!
          </span>
        </div>
      )}
    </div>
  );
};

export default Organizers;
