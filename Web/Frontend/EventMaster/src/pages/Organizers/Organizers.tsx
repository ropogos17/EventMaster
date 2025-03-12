import styles from "./Organizers.module.css";
import Title from "../../components/Title/Title.tsx";
import { useAppDispatch, useAppSelector } from "../../../store/hooks.ts";
import Select from "../../components/Select/Select.tsx";
import { FontAwesomeIcon } from "@fortawesome/react-fontawesome";
import {
  faEnvelope,
  faLocationDot,
  faPhone,
  faSliders,
} from "@fortawesome/free-solid-svg-icons";
import Input from "../../components/Input/Input.tsx";
import { useEffect, useRef, useState } from "react";
import ShortInfoCard from "../../components/ShortInfoCard/ShortInfoCard.tsx";
import { fetchOrganizers, Organizer } from "../../../store/organizers/slice.ts";
import Modal from "../../components/Modal/Modal.tsx";
import RatingStars from "../../components/RatingStars/RatingStars.tsx";
import ReviewCard from "../../components/ReviewCard/ReviewCard.tsx";

const Organizers = () => {
  const { organizers } = useAppSelector((state) => state.organizers);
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
  const [coordinates, setCoordinates] = useState<[number, number] | null>(null);
  const modalRef = useRef<HTMLDialogElement | null>(null);

  const dispatch = useAppDispatch();

  useEffect(() => {
    dispatch(fetchOrganizers());
  }, []);

  useEffect(() => {
    if (chosenOrganizer) {
      getCoordinates();
    }
  }, [chosenOrganizer]);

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

  const getCoordinates = async () => {
    try {
      if (!!chosenOrganizer?.contact?.location === false) {
        return;
      }
      const encodedAddress = encodeURIComponent(
        chosenOrganizer?.contact?.location,
      );
      const response = await fetch(
        `https://nominatim.openstreetmap.org/search?q=${encodedAddress}&format=json&limit=1`,
        {
          headers: {
            "User-Agent": "YourAppName/1.0", // Required by Nominatim's usage policy
          },
        },
      );

      const data = await response.json();

      if (data && data.length > 0) {
        console.log(data);
        setCoordinates([parseFloat(data[0].lat), parseFloat(data[0].lon)]);
      } else {
        return;
      }
    } catch (err) {
      console.error(err);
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
            <div className={styles["contact-infos"]}>
              <div className={styles["info"]}>
                <FontAwesomeIcon icon={faEnvelope} />
                <a
                  href={`mailto:${chosenOrganizer?.contact?.email}`}
                  className={styles["contact-link"]}
                >
                  {chosenOrganizer?.contact?.email || ""}
                </a>
              </div>
              <div className={styles["info"]}>
                <FontAwesomeIcon icon={faPhone} />
                <a
                  href={`tel:${chosenOrganizer?.contact?.phoneNumber}`}
                  className={styles["contact-link"]}
                >
                  {chosenOrganizer?.contact?.phoneNumber || ""}
                </a>
              </div>
              <div className={styles["info"]}>
                <FontAwesomeIcon icon={faLocationDot} />
                <span>{chosenOrganizer?.contact?.location || "-"}</span>
              </div>
            </div>
          </div>
        </div>

        {!!coordinates && (
          <div className={styles["map"]}>
            <iframe
              width={"95%"}
              height={200}
              src={`https://www.openstreetmap.org/export/embed.html?bbox=${coordinates[1] - 0.01},${coordinates[0] - 0.01},${coordinates[1] + 0.01},${coordinates[0] + 0.01}&layer=mapnik&marker=${coordinates[0]},${coordinates[1]}`}
            ></iframe>
          </div>
        )}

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

      {organizers && (
        <div className={styles["organizers"]}>
          {filteredOrganizers.map((organizer) => {
            return (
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
            );
          })}
        </div>
      )}
    </div>
  );
};

export default Organizers;
