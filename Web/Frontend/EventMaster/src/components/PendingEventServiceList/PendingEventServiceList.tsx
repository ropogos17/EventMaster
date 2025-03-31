import React from "react";
import { PendingEvent } from "../../../store/events/slice.ts";
import styles from "./PendingEventServiceList.module.css";
import ServiceCard from "../ServiceCard/ServiceCard.tsx";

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
  const eventServices = event?.eventServices || event?.services;
  return (
    <>
      <h2 className={styles["title"]}>
        {renderType === "Gift" ? "Ajándékok" : "Szolgáltatások"}
      </h2>
      <div className={styles["services"]}>
        {eventServices &&
          eventServices?.map((service) =>
            type === "Client" ? (
              <ServiceCard
                key={service.name}
                title={
                  service.name +
                  `${service.price ? `(${service.price} Ft)` : ""}`
                }
                value={
                  service.isCoupon ? "kupon" : service.isGift ? "ajándék" : ""
                }
                status={"Default"}
                serviceStyles={{
                  margin: "0.7rem 0",
                }}
              />
            ) : (
              <ServiceCard
                key={service.name}
                title={service.name}
                id={service.id}
                editPrice={true}
                value={service.isCoupon ? "kupon" : null}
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
              title={service.eventService.name}
              value={
                service.eventService.isCoupon
                  ? "kupon"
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
              <>Nincs megjeleníthető ajándék!</>
            )}
          </>
        )}
      </div>
    </>
  );
};

export default PendingEventServiceList;
