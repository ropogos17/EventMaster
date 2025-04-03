import React from "react";
import { PendingEvent } from "../../../store/events/slice.ts";
import styles from "./PendingEventServiceList.module.css";
import ServiceCard from "../ServiceCard/ServiceCard.tsx";
import { useAppSelector } from "../../../store/hooks.ts";
import { l } from "../../utils/translate.ts";

type OfferEventService = {
  id: number;
  price: number;
  eventService: {
    id: number;
    isCoupon: boolean;
    isGift: boolean;
    name: string;
  };
};

type PendingEventServiceListProps = {
  event?: PendingEvent;
  offerEventServices?: OfferEventService[];
  gifts?: { id: number; name: string }[];
  type: "Client" | "Organizer";
  renderType?: "Gift" | "EventService";
};

const PendingEventServiceList: React.FC<PendingEventServiceListProps> = ({
  event,
  offerEventServices,
  type,
  gifts,
  renderType,
}) => {
  const { dictionary } = useAppSelector((state) => state.user);
  const eventServices = event?.eventServices || event?.services;
  return (
    <>
      <h2 className={styles["title"]}>
        {renderType === "Gift"
          ? l(dictionary, "gifts")
          : l(dictionary, "services")}
      </h2>
      <div className={styles["services"]}>
        {eventServices &&
          eventServices?.map((service) =>
            type === "Client" ? (
              <ServiceCard
                key={service.name}
                title={
                  l(dictionary, service.name) +
                  `${service.price ? `(${service.price} Ft)` : ""}`
                }
                value={
                  service.isCoupon
                    ? l(dictionary, "coupon")
                    : service.isGift
                      ? l(dictionary, "gift")
                      : ""
                }
                status={"Default"}
                serviceStyles={{
                  margin: "0.7rem 0",
                }}
              />
            ) : (
              <ServiceCard
                key={service.name}
                title={l(dictionary, service.name)}
                id={service.id}
                editPrice={true}
                value={service.isCoupon ? l(dictionary, "coupon") : null}
                status={"Default"}
                serviceStyles={{
                  margin: "0.7rem 0",
                }}
              />
            ),
          )}
        {offerEventServices &&
          offerEventServices.map((service) => (
            <ServiceCard
              key={service.eventService.name}
              title={l(dictionary, service.eventService.name)}
              value={
                service.eventService.isCoupon
                  ? l(dictionary, "coupon")
                  : service.price
                    ? `${service.price} Ft`
                    : ""
              }
              status={"Default"}
              serviceStyles={{
                margin: "0.7rem 0",
              }}
            />
          ))}
        {renderType === "Gift" && (
          <>
            {gifts ? (
              gifts.map((gift) => (
                <ServiceCard
                  key={gift.id}
                  title={gift.name}
                  status={"Default"}
                  serviceStyles={{
                    margin: "0.7rem 0",
                  }}
                />
              ))
            ) : (
              <>{l(dictionary, "no_gifts")}</>
            )}
          </>
        )}
      </div>
    </>
  );
};

export default PendingEventServiceList;
