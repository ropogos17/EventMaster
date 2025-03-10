import React from "react";
import serviceCardStyles from "./ServiceCard.module.css";
import Input from "../Input/Input.tsx";
import Select from "../Select/Select.tsx";
import Button from "../Button/Button.tsx";
import {
  faPlus,
  faSquareCheck,
  faSquareXmark,
} from "@fortawesome/free-solid-svg-icons";
import { faSquare } from "@fortawesome/free-regular-svg-icons";
import { FontAwesomeIcon } from "@fortawesome/react-fontawesome";

const cardStatus: Record<string, string> = {
  Default: "var(--dark-green)",
  Success: "var(--bright-green)",
  Pending: "var(--yellow)",
  Failed: "var(--red)C4C",
  New: "var(--cyan)",
};

type ServiceCardProps = {
  title?: string | null;
  id?: string | null;
  value?: string | null;
  status: string | "Default";
  giftList?: string[] | null;
  addCard?: (event?: React.MouseEvent<HTMLButtonElement>) => void;
  removeCard?: (event?: React.MouseEvent<HTMLButtonElement>) => void;
  paidEvent?: () => void | null;
  serviceStyles?: {
    width?: string;
    height?: string;
    borderWidth?: string;
    margin?: string;
    padding?: string;
    fontSize?: string;
    border?: string;
  } | null;
  editPrice?: boolean | false;
  onChange?: (
    event?: React.ChangeEvent<HTMLInputElement | HTMLSelectElement>,
  ) => void | null;
};

const ServiceCard: React.FC<ServiceCardProps> = (props) => {
  const {
    title,
    id,
    value,
    status,
    giftList,
    serviceStyles,
    addCard,
    removeCard,
    paidEvent,
    editPrice,
    onChange,
  } = props;
  const styles = {
    backgroundColor: cardStatus[status],
    color:
      status === "New" || status === "Default"
        ? "var(--white)"
        : "var(--black)",
  };
  const propStyles = serviceStyles
    ? Object.fromEntries(
        Object.entries(serviceStyles).filter(([_, value]) => !!value),
      )
    : {};
  return (
    <div
      className={serviceCardStyles.card}
      style={{ ...styles, ...propStyles }}
    >
      {(!!paidEvent || title) && (
        <h3>
          {paidEvent ? (
            <>{status === "Success" ? "Fizetve" : "Nem fizetve"}</>
          ) : (
            title
          )}
        </h3>
      )}
      {giftList && !!onChange && (
        <>
          <Select
            name={"serviceCoupon"}
            options={giftList.map((item) => ({ id: item, value: item }))}
            onChange={onChange}
            styles={{ border: "none", padding: "3px 8px" }}
          />
        </>
      )}
      {!title && !giftList && !!onChange && (
        <Input
          name={"serviceName"}
          type="text"
          placeholder={status === "New" ? "Új kívánság..." : "Új ajándék..."}
          onChange={onChange}
          styles={{ border: "none", padding: "3px 8px" }}
        />
      )}
      <div className={serviceCardStyles["right-value"]}>
        {!!value && <h4 className={serviceCardStyles.value}>{value}</h4>}
        {editPrice && !!onChange && (
          <>
            <Input
              name={`price-${id}`}
              type="number"
              placeholder={"Ár..."}
              onChange={onChange}
              styles={{ border: "none", padding: "3px 8px", width: "40%" }}
            />
            <span className={serviceCardStyles.value}>Ft</span>
          </>
        )}
        {(!!addCard || !!removeCard) && (
          <Button
            buttonEvent={addCard || removeCard || (() => {})}
            styles={{
              backgroundColor: addCard ? "var(--cyan)" : "var(--red)C4C",
              borderRadius: "50%",
              color: "var(--white)",
              width: "22px",
              height: "22px",
            }}
          >
            <FontAwesomeIcon
              icon={faPlus}
              style={{ rotate: addCard ? "0deg" : "45deg" }}
            />
          </Button>
        )}
        {paidEvent && (
          <FontAwesomeIcon
            icon={
              status === "Success"
                ? faSquareCheck
                : status === "Pending"
                  ? faSquare
                  : faSquareXmark
            }
          />
        )}
      </div>
    </div>
  );
};

export default ServiceCard;
