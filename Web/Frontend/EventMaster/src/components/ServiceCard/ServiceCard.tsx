import React, { useRef, useState } from "react";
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
import { useAppSelector } from "../../../store/hooks.ts";
import { l } from "../../utils/translate.ts";

const cardStatus: Record<string, string> = {
  Default: "var(--dark-green)",
  Success: "var(--bright-green)",
  Pending: "var(--yellow)",
  Failed: "var(--red)",
  New: "var(--cyan)",
};

type ServiceCardProps = {
  title?: string | null;
  id?: number | null; // service id
  eventId?: number | null;
  value?: string | null;
  status: string | "Default";
  giftList?: string[] | null;
  addCard?: (newItem: string | null) => void;
  removeCard?: (removeItem: string | null) => void;
  paidEvent?: () => void | null;
  serviceStyles?: {
    width?: string;
    height?: string;
    borderWidth?: string;
    margin?: string;
    padding?: string;
    fontSize?: string;
    border?: string;
    cursor?: string;
  } | null;
  editPrice?: boolean | false;
  toggleStatus?: (eventId: number, eventServiceId: number) => void;
};

const ServiceCard: React.FC<ServiceCardProps> = (props) => {
  const [inputValue, setInputValue] = useState<string | null>(null);
  const { dictionary } = useAppSelector((state) => state.user);
  const newServiceRef = useRef<HTMLInputElement | null>(null);
  const priceRef = useRef<HTMLInputElement | null>(null);
  const selectRef = useRef<HTMLSelectElement | null>(null);

  const {
    title,
    id,
    eventId,
    value,
    status,
    giftList,
    serviceStyles,
    addCard,
    removeCard,
    paidEvent,
    editPrice,
    toggleStatus,
  } = props;
  const styles = {
    backgroundColor: cardStatus[status],
    color:
      status === "New" || status === "Default"
        ? "var(--white)"
        : "var(--black)",
    cursor: toggleStatus ? "pointer" : "auto",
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
      onClick={() => {
        if (eventId && id && toggleStatus) {
          toggleStatus(eventId, id);
        } else if (paidEvent) {
          paidEvent();
        }
      }}
    >
      {(!!paidEvent || title) && (
        <h3>
          {paidEvent ? (
            <>
              {status === "Success"
                ? l(dictionary, "paid")
                : l(dictionary, "not_paid")}
            </>
          ) : (
            title
          )}
        </h3>
      )}
      {giftList && (
        <>
          <Select
            name={"serviceCoupon"}
            ref={selectRef}
            placeholder={l(dictionary, "select_coupon")}
            options={giftList.map((item) => ({ id: item, value: item }))}
            onChange={(e) => {
              if (e) setInputValue(e.target.value);
            }}
            styles={{ border: "none", padding: "3px 8px" }}
          />
        </>
      )}
      {!title && !giftList && !paidEvent && (
        <Input
          name={"serviceName"}
          type="text"
          ref={newServiceRef}
          placeholder={
            status === "New"
              ? l(dictionary, "new_wish")
              : l(dictionary, "new_gift")
          }
          onKeyDown={() => {
            if (newServiceRef?.current) {
              newServiceRef.current.value = "";
            }
            if (addCard) {
              addCard(inputValue || "");
              setInputValue(null);
            }
          }}
          onChange={(e) => {
            if (e) setInputValue(e.target.value);
          }}
          styles={{ border: "none", padding: "3px 8px" }}
        />
      )}
      <div className={serviceCardStyles["right-value"]}>
        {!!value && <h4 className={serviceCardStyles.value}>{value}</h4>}
        {editPrice && (
          <>
            <Input
              name={`price-${id}`}
              type="number"
              placeholder={l(dictionary, "price")}
              ref={priceRef}
              min={0}
              required={editPrice}
              onChange={(e) => {
                if (e) setInputValue(e.target.value);
              }}
              onKeyDown={() => {
                if (priceRef?.current) {
                  priceRef.current.value = "";
                }
                if (addCard) {
                  addCard(inputValue || "");
                  setInputValue(null);
                }
              }}
              styles={{ border: "none", padding: "3px 8px", width: "100%" }}
            />
            <span className={serviceCardStyles.value}>Ft</span>
          </>
        )}
        {(!!addCard || !!removeCard) && (
          <Button
            buttonEvent={() => {
              if (newServiceRef?.current) {
                newServiceRef.current.value = "";
              }
              if (priceRef?.current) {
                priceRef.current.value = "";
              }
              if (selectRef?.current) {
                selectRef.current.value = "";
              }
              if (addCard) {
                setInputValue(null);
                addCard(inputValue || "");
              } else if (removeCard) {
                removeCard(title || "");
              }
            }}
            styles={{
              backgroundColor:
                addCard && status === "New"
                  ? "var(--dark-green)"
                  : addCard && status === "Default"
                    ? "var(--cyan)"
                    : "var(--red)",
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
