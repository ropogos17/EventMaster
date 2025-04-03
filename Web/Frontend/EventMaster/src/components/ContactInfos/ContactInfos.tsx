import React, { useEffect, useState } from "react";
import { FontAwesomeIcon } from "@fortawesome/react-fontawesome";
import {
  faEnvelope,
  faLocationDot,
  faPhone,
} from "@fortawesome/free-solid-svg-icons";
import { Organizer } from "../../../store/organizers/slice.ts";
import styles from "./ContactInfos.module.css";

type ContactInfosProps = {
  chosenOrganizer?: Organizer | null;
  contactData?: {
    email: string;
    phoneNumber: string;
    location: string;
  };
};

const ContactInfos: React.FC<ContactInfosProps> = ({
  chosenOrganizer,
  contactData,
}) => {
  const [coordinates, setCoordinates] = useState<[number, number] | null>(null);

  // Triggers the getCoordinates function whenever the chosen organizer or contact data changes.
  useEffect(() => {
    if (chosenOrganizer || contactData) {
      getCoordinates();
    }
  }, [chosenOrganizer]);

  // Fetches geographic coordinates based on the chosen organizer's or contact's location using the Nominatim API.
  const getCoordinates = async () => {
    try {
      if (
        !!chosenOrganizer?.contact?.location === false &&
        !!contactData?.location === false
      ) {
        return;
      }
      const encodedAddress = encodeURIComponent(
        chosenOrganizer?.contact?.location || contactData?.location || "",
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

  return (
    <>
      <div className={styles["contact-infos"]}>
        <div className={styles["info"]}>
          <FontAwesomeIcon icon={faEnvelope} />
          <a
            href={`mailto:${chosenOrganizer?.contact?.email || contactData?.email}`}
            className={styles["contact-link"]}
          >
            {chosenOrganizer?.contact?.email || contactData?.email || ""}
          </a>
        </div>
        <div className={styles["info"]}>
          <FontAwesomeIcon icon={faPhone} />
          <a
            href={`tel:${chosenOrganizer?.contact?.phoneNumber || contactData?.phoneNumber}`}
            className={styles["contact-link"]}
          >
            {chosenOrganizer?.contact?.phoneNumber ||
              contactData?.phoneNumber ||
              ""}
          </a>
        </div>
        <div className={styles["info"]}>
          <FontAwesomeIcon icon={faLocationDot} />
          <span>
            {chosenOrganizer?.contact?.location || contactData?.location || "-"}
          </span>
        </div>
      </div>
      {!!coordinates && (
        <div className={styles["map"]}>
          <iframe
            width={"100%"}
            height={200}
            src={`https://www.openstreetmap.org/export/embed.html?bbox=${coordinates[1] - 0.01},${coordinates[0] - 0.01},${coordinates[1] + 0.01},${coordinates[0] + 0.01}&layer=mapnik&marker=${coordinates[0]},${coordinates[1]}`}
          ></iframe>
        </div>
      )}
    </>
  );
};

export default ContactInfos;
